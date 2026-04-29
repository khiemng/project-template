using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using OpenIddict.Abstractions;

namespace IdentityAdmin.Web.Extensions
{
    public static class OpenIddictServiceCollectionExtensions
    {
        public static IServiceCollection AddConfiguredOpenIddict(
            this IServiceCollection services,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            services.AddOpenIddict()
                .AddCore(options =>
                {
                    options.UseEntityFrameworkCore()
                        .UseDbContext<IdentityAdminDbContext>();
                })
                .AddServer(options =>
                {
                    options.SetAuthorizationEndpointUris("/connect/authorize")
                        .SetTokenEndpointUris("/connect/token")
                        .SetUserInfoEndpointUris("/connect/userinfo")
                        .RequireProofKeyForCodeExchange()
                        .RegisterScopes(
                            OpenIddictConstants.Scopes.OpenId,
                            OpenIddictConstants.Scopes.Profile,
                            OpenIddictConstants.Scopes.Email,
                            OpenIddictConstants.Scopes.OfflineAccess,
                            OpenIddictConstants.Scopes.Roles)
                        .UseAspNetCore()
                        .EnableAuthorizationEndpointPassthrough()
                        .EnableTokenEndpointPassthrough()
                        .EnableUserInfoEndpointPassthrough();

                    options.SetAccessTokenLifetime(TimeSpan.FromMinutes(15));
                    options.SetRefreshTokenLifetime(TimeSpan.FromDays(7));

                    var isAzureAppService =
                        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID"));

                    if (environment.IsDevelopment() && !isAzureAppService)
                    {
                        options.AddDevelopmentSigningCertificate()
                            .AddDevelopmentEncryptionCertificate();
                    }
                    else
                    {
                        options.AddEphemeralSigningKey()
                            .AddEphemeralEncryptionKey();
                    }

                    options.DisableAccessTokenEncryption();

                    options.AllowClientCredentialsFlow()
                        .AllowAuthorizationCodeFlow()
                        .AllowRefreshTokenFlow();

                    var issuer = configuration["OpenIddict:Issuer"];
                    if (!string.IsNullOrWhiteSpace(issuer))
                    {
                        options.SetIssuer(new Uri(issuer));
                    }

                    options.RegisterScopes("user-management-api");
                });

            return services;
        }
    }
}