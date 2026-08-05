using FluentAssertions;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Users.Commands.AddUser;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.Infrastructure.Services.Outbox;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace IdentityAdmin.UnitTest.Users
{
    public class AddUserHandlerTests
    {
        [Fact]
        public async Task Handle_WhenRequestIsValid_CreatesUserAndEnqueuesPasswordEmail()
        {
            await using var context = await CreateContextAsync();
            var emailOutboxService = new Mock<IEmailOutboxService>(MockBehavior.Strict);
            emailOutboxService
                .Setup(service => service.EnqueueAsync(
                    "user@example.com",
                    EmailTemplates.Subjects.SetPassword,
                    It.Is<string>(body => body.Contains("https://identity.example.com/Auth/ResetPassword", StringComparison.OrdinalIgnoreCase)),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            await using var handlerScope = CreateHandlerScope(context, emailOutboxService.Object);

            var result = await handlerScope.Handler.Handle(new AddUserCommand
            {
                UserName = "user@example.com",
                Email = "user@example.com",
                FirstName = "Test",
                LastName = "User",
                AuthenticationType = "Local",
                RoleIds = []
            }, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Message.Should().Be(AppStrings.Success.UserCreated);

            var createdUser = await context.ApplicationUsers.SingleAsync(user => user.Email == "user@example.com");
            createdUser.UserName.Should().Be("user@example.com");
            createdUser.FirstName.Should().Be("Test");
            createdUser.LastName.Should().Be("User");

            emailOutboxService.VerifyAll();
        }

        [Fact]
        public async Task Handle_WhenOutboxEnqueueFails_RollsBackUserCreation()
        {
            await using var context = await CreateContextAsync();
            var emailOutboxService = new Mock<IEmailOutboxService>(MockBehavior.Strict);
            emailOutboxService
                .Setup(service => service.EnqueueAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Outbox failure"));

            await using var handlerScope = CreateHandlerScope(context, emailOutboxService.Object);

            Func<Task> act = () => handlerScope.Handler.Handle(new AddUserCommand
            {
                UserName = "rollback@example.com",
                Email = "rollback@example.com",
                FirstName = "Rollback",
                LastName = "User",
                AuthenticationType = "Local",
                RoleIds = []
            }, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Outbox failure");
            (await context.ApplicationUsers.CountAsync()).Should().Be(0);
            (await context.OutboxMessages.CountAsync()).Should().Be(0);
        }

        private static HandlerScope CreateHandlerScope(IdentityAdminDbContext context, IEmailOutboxService emailOutboxService)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [AppStrings.ConfigKeys.IdentityServerBaseUrl] = "https://identity.example.com"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDataProtection().SetApplicationName("IdentityAdmin.UnitTest");
            services.AddScoped<IdentityAdminDbContext>(_ => context);
            services.AddScoped<IIdentityAdminDbContext>(_ => context);
            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<IdentityAdminDbContext>()
                .AddDefaultTokenProviders();

            services.AddSingleton(configuration);
            services.AddSingleton<IConfiguration>(configuration);
            services.AddScoped<IEmailOutboxService>(_ => emailOutboxService);
            services.AddScoped<AddUserHandler>();

            var provider = services.BuildServiceProvider();
            var scope = provider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<AddUserHandler>();

            return new HandlerScope(provider, scope, handler);
        }

        private sealed class HandlerScope : IAsyncDisposable
        {
            private readonly ServiceProvider _provider;
            private readonly IServiceScope _scope;

            public HandlerScope(ServiceProvider provider, IServiceScope scope, AddUserHandler handler)
            {
                _provider = provider;
                _scope = scope;
                Handler = handler;
            }

            public AddUserHandler Handler { get; }

            public ValueTask DisposeAsync()
            {
                _scope.Dispose();
                _provider.Dispose();
                return ValueTask.CompletedTask;
            }
        }

        private static async Task<IdentityAdminDbContext> CreateContextAsync()
        {
            var connection = new Microsoft.Data.Sqlite.SqliteConnection("Filename=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new IdentityAdminDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }
    }
}