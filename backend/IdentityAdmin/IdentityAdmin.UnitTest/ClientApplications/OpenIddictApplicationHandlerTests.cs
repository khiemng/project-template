using System.Text.Json;
using FluentAssertions;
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
    }
}