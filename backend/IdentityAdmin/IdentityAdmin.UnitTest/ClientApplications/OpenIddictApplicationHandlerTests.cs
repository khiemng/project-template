using System.Text.Json;
using FluentAssertions;
using IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.UpdateOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplications;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using OpenIddict.Abstractions;
using OpenIddict.EntityFrameworkCore.Models;

namespace IdentityAdmin.UnitTest.ClientApplications
{
    public class OpenIddictApplicationHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new IdentityAdminDbContext(options);
        }

        [Fact]
        public async Task CreateOpenIddictApplication_PersistsNormalizedApplication()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new CreateOpenIddictApplicationHandler(db, NullLogger<CreateOpenIddictApplicationHandler>.Instance);

            var result = await handler.Handle(new CreateOpenIddictApplicationCommand
            {
                ClientId = "  alpha-client  ",
                DisplayName = "  Alpha Client  ",
                ClientType = "Confidential",
                ConsentType = "Explicit",
                RedirectUris = ["https://localhost/signin-oidc", "https://localhost/signin-oidc"],
                PostLogoutRedirectUris = ["https://localhost/signout-callback"],
                Permissions = [OpenIddictConstants.Permissions.Endpoints.Token, OpenIddictConstants.Permissions.Endpoints.Token],
                RequirePkce = true
            }, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.ClientId.Should().Be("alpha-client");
            result.Data.ClientSecret.Should().NotBeNullOrWhiteSpace();

            var created = await db.OpenIddictApplications.SingleAsync(item => item.ClientId == "alpha-client");
            created.DisplayName.Should().Be("Alpha Client");
            created.ClientType.Should().Be("confidential");
            created.ConsentType.Should().Be("explicit");
            created.ClientSecret.Should().Be(result.Data.ClientSecret);
            created.RedirectUris.Should().Contain("signin-oidc");
            created.Permissions.Should().Contain(OpenIddictConstants.Permissions.Endpoints.Token);
            created.Requirements.Should().Contain(OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange);
            created.ConcurrencyToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task CreateOpenIddictApplication_WithDuplicateClientId_ReturnsFailureAndDoesNotPersistApplication()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            await db.OpenIddictApplications.AddAsync(new OpenIddictEntityFrameworkCoreApplication
            {
                Id = "app-1",
                ClientId = "alpha-client",
                DisplayName = "Alpha",
                ClientType = "confidential",
                ConsentType = "explicit"
            });

            await db.SaveChangesAsync();

            var handler = new CreateOpenIddictApplicationHandler(db, NullLogger<CreateOpenIddictApplicationHandler>.Instance);

            var result = await handler.Handle(new CreateOpenIddictApplicationCommand
            {
                ClientId = "alpha-client",
                DisplayName = "Alpha Duplicate",
                ClientType = "Confidential",
                ConsentType = "Explicit",
                RedirectUris = ["https://localhost/signin-oidc"],
                Permissions = [OpenIddictConstants.Permissions.Endpoints.Token],
                RequirePkce = false
            }, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Client id already exists.");
            (await db.OpenIddictApplications.CountAsync()).Should().Be(1);
            (await db.OpenIddictApplications.SingleAsync()).DisplayName.Should().Be("Alpha");
        }

        [Fact]
        public async Task GetOpenIddictApplications_WithSearch_ReturnsPagedResults()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            await db.OpenIddictApplications.AddRangeAsync(
                new OpenIddictEntityFrameworkCoreApplication
                {
                    Id = "app-1",
                    ClientId = "alpha-client",
                    DisplayName = "Alpha",
                    ClientType = "confidential",
                    ConsentType = "explicit",
                    ClientSecret = "hashed",
                    RedirectUris = JsonSerializer.Serialize(new[] { "https://localhost/callback" }),
                    Requirements = JsonSerializer.Serialize(new[] { OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange })
                },
                new OpenIddictEntityFrameworkCoreApplication
                {
                    Id = "app-2",
                    ClientId = "beta-client",
                    DisplayName = "Beta",
                    ClientType = "public",
                    ConsentType = "explicit"
                });

            await db.SaveChangesAsync();

            var handler = new GetOpenIddictApplicationsHandler(db);

            var result = await handler.Handle(new GetOpenIddictApplicationsQuery
            {
                Search = "alpha",
                Page = 1,
                PageSize = 10
            }, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.Items.Should().ContainSingle();
            result.Data.TotalCount.Should().Be(1);
            result.Data.Items[0].ClientId.Should().Be("alpha-client");
            result.Data.Items[0].HasClientSecret.Should().BeTrue();
            result.Data.Items[0].RequirePkce.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateOpenIddictApplication_UpdatesFieldsAndPreservesRequirements()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            await db.OpenIddictApplications.AddAsync(new OpenIddictEntityFrameworkCoreApplication
            {
                Id = "app-1",
                ClientId = "alpha-client",
                DisplayName = "Alpha",
                ClientType = "confidential",
                ConsentType = "explicit",
                Requirements = JsonSerializer.Serialize(new[] { "custom-requirement" })
            });
            await db.SaveChangesAsync();

            var handler = new UpdateOpenIddictApplicationHandler(db, NullLogger<UpdateOpenIddictApplicationHandler>.Instance);

            var result = await handler.Handle(new UpdateOpenIddictApplicationCommand
            {
                Id = "app-1",
                ClientId = "alpha-client-updated",
                DisplayName = "Alpha Updated",
                ConsentType = "systematic",
                RedirectUris = ["https://localhost/signin-oidc"],
                PostLogoutRedirectUris = ["https://localhost/signout-callback"],
                Permissions = [OpenIddictConstants.Permissions.Endpoints.Token],
                RequirePkce = true
            }, CancellationToken.None);

            result.Success.Should().BeTrue();

            var updated = await db.OpenIddictApplications.SingleAsync(item => item.Id == "app-1");
            updated.ClientId.Should().Be("alpha-client-updated");
            updated.DisplayName.Should().Be("Alpha Updated");
            updated.ConsentType.Should().Be("systematic");
            updated.RedirectUris.Should().Contain("signin-oidc");
            updated.PostLogoutRedirectUris.Should().Contain("signout-callback");
            updated.Requirements.Should().Contain("custom-requirement");
            updated.Requirements.Should().Contain(OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange);
        }

        [Fact]
        public async Task DeleteOpenIddictApplication_RemovesApplicationAndDependencies()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            await db.OpenIddictApplications.AddAsync(new OpenIddictEntityFrameworkCoreApplication
            {
                Id = "app-1",
                ClientId = "alpha-client",
                DisplayName = "Alpha",
                ClientType = "confidential",
                ConsentType = "explicit"
            });

            var authorization = new OpenIddictEntityFrameworkCoreAuthorization
            {
                Id = "auth-1",
                Status = "valid",
                Subject = "subject-1",
                Type = "permanent"
            };
            db.Entry(authorization).Property("ApplicationId").CurrentValue = "app-1";
            await db.OpenIddictAuthorizations.AddAsync(authorization);

            var tokenWithApplication = new OpenIddictEntityFrameworkCoreToken
            {
                Id = "token-1",
                Status = "valid",
                Subject = "subject-1",
                Type = "refresh_token"
            };
            db.Entry(tokenWithApplication).Property("ApplicationId").CurrentValue = "app-1";
            db.Entry(tokenWithApplication).Property("AuthorizationId").CurrentValue = "auth-1";

            var tokenWithAuthorizationOnly = new OpenIddictEntityFrameworkCoreToken
            {
                Id = "token-2",
                Status = "valid",
                Subject = "subject-1",
                Type = "authorization_code"
            };
            db.Entry(tokenWithAuthorizationOnly).Property("AuthorizationId").CurrentValue = "auth-1";

            await db.OpenIddictTokens.AddRangeAsync(
                tokenWithApplication,
                tokenWithAuthorizationOnly);

            await db.SaveChangesAsync();

            var handler = new DeleteOpenIddictApplicationHandler(db, NullLogger<DeleteOpenIddictApplicationHandler>.Instance);

            var result = await handler.Handle(new DeleteOpenIddictApplicationCommand
            {
                Id = "app-1"
            }, CancellationToken.None);

            result.Success.Should().BeTrue();
            (await db.OpenIddictApplications.CountAsync()).Should().Be(0);
            (await db.OpenIddictAuthorizations.CountAsync()).Should().Be(0);
            (await db.OpenIddictTokens.CountAsync()).Should().Be(0);
        }

        [Fact]
        public async Task DeleteOpenIddictApplication_WhenApplicationDoesNotExist_ReturnsFailure()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new DeleteOpenIddictApplicationHandler(db, NullLogger<DeleteOpenIddictApplicationHandler>.Instance);

            var result = await handler.Handle(new DeleteOpenIddictApplicationCommand
            {
                Id = "missing-app"
            }, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("OpenIddict application not found.");
            (await db.OpenIddictApplications.CountAsync()).Should().Be(0);
            (await db.OpenIddictAuthorizations.CountAsync()).Should().Be(0);
            (await db.OpenIddictTokens.CountAsync()).Should().Be(0);
        }
    }
}