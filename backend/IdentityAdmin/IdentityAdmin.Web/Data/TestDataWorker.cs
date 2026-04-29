using OpenIddict.Abstractions;

namespace IdentityAdmin.Web.Data
{
    /// <summary>
    /// Seeds OpenIddict applications from configuration (appsettings / environment) instead of hardcoding.
    /// Inherits BackgroundService so seeding runs in ExecuteAsync — exceptions here do NOT crash the host.
    /// </summary>
    public class TestDataWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TestDataWorker> _logger;

        public TestDataWorker(
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            ILogger<TestDataWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await SeedAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TestDataWorker failed to seed OpenIddict data. The application will continue.");
                // Do NOT rethrow — rethrowing here kills the host
            }
        }

        private async Task SeedAsync(CancellationToken cancellationToken)
        {
            await using var scope = _serviceProvider.CreateAsyncScope();
            var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

            var apiScope = _configuration["OpenIddict:ApiScope"] ?? "user-management-api";

            // mf-host
            var mfSection = _configuration.GetSection("OpenIddict:Clients:MfHost");
            var mfClientId = mfSection["ClientId"] ?? "mf-host";

            if (await manager.FindByClientIdAsync(mfClientId, cancellationToken) is null)
            {
                var descriptor = new OpenIddictApplicationDescriptor
                {
                    ClientId = mfClientId,
                    DisplayName = mfSection["DisplayName"] ?? "Micro FrontEnd Host"
                };

                foreach (var uri in mfSection.GetSection("RedirectUris").Get<string[]>() ?? Array.Empty<string>())
                    descriptor.RedirectUris.Add(new Uri(uri));

                foreach (var uri in mfSection.GetSection("PostLogoutRedirectUris").Get<string[]>() ?? Array.Empty<string>())
                    descriptor.PostLogoutRedirectUris.Add(new Uri(uri));

                descriptor.Permissions.UnionWith(new[]
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Roles,
                    OpenIddictConstants.Scopes.OpenId,
                    OpenIddictConstants.Scopes.OfflineAccess
                });

                if (bool.TryParse(mfSection["RequirePkce"], out var requirePkce) && requirePkce)
                    descriptor.Requirements.Add(OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange);

                await manager.CreateAsync(descriptor, cancellationToken);
                _logger.LogInformation("Seeded OpenIddict client {ClientId}", mfClientId);
            }

            // user-management-api-client
            var umSection = _configuration.GetSection("OpenIddict:Clients:UserManagement");
            var umClientId = umSection["ClientId"] ?? "user-management-api-client";

            if (await manager.FindByClientIdAsync(umClientId, cancellationToken) is null)
            {
                var descriptor = new OpenIddictApplicationDescriptor
                {
                    ClientId = umClientId,
                    ClientSecret = umSection["ClientSecret"],
                    DisplayName = umSection["DisplayName"] ?? "User Management API Client"
                };

                descriptor.Permissions.UnionWith(new[]
                {
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                    OpenIddictConstants.Permissions.Prefixes.Scope + apiScope
                });

                await manager.CreateAsync(descriptor, cancellationToken);
                _logger.LogInformation("Seeded OpenIddict client {ClientId}", umClientId);
            }
        }
    }
}