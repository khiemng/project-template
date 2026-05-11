using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using FluentAssertions;
using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplications;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Features.Users.Services.Interfaces;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IdentityAdmin.UnitTest.ClientApplications
{
    public class ClientApplicationsApiTests : IClassFixture<ClientApplicationsApiTests.TestApplicationFactory>
    {
        private readonly TestApplicationFactory _factory;

        public ClientApplicationsApiTests(TestApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAll_WithoutPermission_ReturnsForbidden()
        {
            _factory.SetApplications([]);
            using var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Test-UserId", Guid.NewGuid().ToString());

            var response = await client.GetAsync("/api/client-applications?page=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetAll_WithPermission_ReturnsSeededApplication()
        {
            _factory.SetApplications(
            [
                new OpenIddictApplicationListItemDto(
                    Id: "integration-app",
                    ClientId: "integration-client",
                    DisplayName: "Integration Client",
                    ClientType: "confidential",
                    ConsentType: "explicit",
                    HasClientSecret: true,
                    RedirectUriCount: 1,
                    RequirePkce: true)
            ]);

            using var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Test-UserId", Guid.NewGuid().ToString());
            client.DefaultRequestHeaders.Add("X-Test-Permissions", "System.ApplicationManagement.Read");

            var listResponse = await client.GetAsync("/api/client-applications?page=1&pageSize=10&search=integration");
            listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var payload = await listResponse.Content.ReadAsStringAsync();
            payload.Should().Contain("integration-client");
            payload.Should().Contain("Integration Client");
        }

        public sealed class TestApplicationFactory : WebApplicationFactory<Program>
        {
            private readonly ClientApplicationsMediator _mediator = new();

            protected override void ConfigureWebHost(IWebHostBuilder builder)
            {
                builder.UseEnvironment("Development");

                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IUserPermissionService>();
                    services.RemoveAll<IMediator>();
                    services.RemoveAll<ISender>();
                    services.RemoveAll<IPublisher>();

                    services.AddSingleton<IMediator>(_mediator);
                    services.AddSingleton<ISender>(_mediator);
                    services.AddSingleton<IPublisher>(_mediator);

                    services.AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                        options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                    }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });

                    services.AddHttpContextAccessor();
                    services.AddScoped<IUserPermissionService, HeaderPermissionService>();
                });
            }

            public void SetApplications(IReadOnlyList<OpenIddictApplicationListItemDto> applications)
            {
                _mediator.SetApplications(applications);
            }
        }

        private sealed class ClientApplicationsMediator : IMediator
        {
            private IReadOnlyList<OpenIddictApplicationListItemDto> _applications = [];

            public void SetApplications(IReadOnlyList<OpenIddictApplicationListItemDto> applications)
            {
                _applications = applications;
            }

            public Task Publish(object notification, CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
                where TNotification : INotification
            {
                return Task.CompletedTask;
            }

            public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
            {
                if (request is GetOpenIddictApplicationsQuery query)
                {
                    var filtered = string.IsNullOrWhiteSpace(query.Search)
                        ? _applications
                        : _applications.Where(item =>
                            item.ClientId.Contains(query.Search, StringComparison.OrdinalIgnoreCase)
                            || item.DisplayName.Contains(query.Search, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    var page = new OpenIddictApplicationPageDto(filtered, query.Page, query.PageSize, filtered.Count);
                    return Task.FromResult((TResponse)(object)Result<OpenIddictApplicationPageDto>.Ok(page));
                }

                throw new NotSupportedException($"Request type {request.GetType().Name} is not configured in the test mediator.");
            }

            public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
                where TRequest : IRequest
            {
                throw new NotSupportedException($"Request type {request.GetType().Name} is not configured in the test mediator.");
            }

            public Task<object?> Send(object request, CancellationToken cancellationToken = default)
            {
                throw new NotSupportedException($"Request type {request.GetType().Name} is not configured in the test mediator.");
            }

            public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default)
            {
                throw new NotSupportedException();
            }

            public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default)
            {
                throw new NotSupportedException();
            }
        }

        private sealed class HeaderPermissionService : IUserPermissionService
        {
            private readonly IHttpContextAccessor _httpContextAccessor;

            public HeaderPermissionService(IHttpContextAccessor httpContextAccessor)
            {
                _httpContextAccessor = httpContextAccessor;
            }

            public Task<List<string>> GetUserPermissionsAsync(Guid userId)
            {
                var headerValue = _httpContextAccessor.HttpContext?.Request.Headers["X-Test-Permissions"].ToString();
                var permissions = string.IsNullOrWhiteSpace(headerValue)
                    ? []
                    : headerValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

                return Task.FromResult(permissions);
            }
        }

        private sealed class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
        {
            public const string SchemeName = "Test";

            public TestAuthHandler(
                IOptionsMonitor<AuthenticationSchemeOptions> options,
                ILoggerFactory logger,
                UrlEncoder encoder)
                : base(options, logger, encoder)
            {
            }

            protected override Task<AuthenticateResult> HandleAuthenticateAsync()
            {
                var userId = Request.Headers.TryGetValue("X-Test-UserId", out var headerValue)
                    ? headerValue.ToString()
                    : Guid.NewGuid().ToString();

                var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Name, "Integration Test User")
                ], SchemeName);

                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, SchemeName);

                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
        }
    }
}