using FluentAssertions;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.UpdateOpenIddictApplication;
using IdentityAdmin.IntegrationTest.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;

namespace IdentityAdmin.IntegrationTest.ClientApplications
{
    public class ClientApplicationsIntegrationTests
    {
        [Fact]
        public async Task CreateOpenIddictApplication_ShouldPersistApplication()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var handler = scope.ServiceProvider.GetRequiredService<CreateOpenIddictApplicationHandler>();
            var result = await handler.Handle(new CreateOpenIddictApplicationCommand
            {
                ClientId = "integration-client",
                DisplayName = "Integration Client",
                ClientType = "confidential",
                ConsentType = "explicit",
                RedirectUris = ["https://localhost/signin-oidc"],
                PostLogoutRedirectUris = ["https://localhost/signout-callback"],
                Permissions = ["ept"],
                RequirePkce = true
            }, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var db = scope.ServiceProvider.GetRequiredService<IdentityAdmin.Infrastructure.Contexts.IdentityAdminDbContext>();
            var persisted = await db.OpenIddictApplications.SingleAsync(item => item.ClientId == "integration-client");
            persisted.DisplayName.Should().Be("Integration Client");
            persisted.ClientType.Should().Be("confidential");
            persisted.Requirements.Should().Contain(OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange);
        }

        [Fact]
        public async Task UpdateOpenIddictApplication_ShouldUpdateApplicationFields()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<IdentityAdmin.Infrastructure.Contexts.IdentityAdminDbContext>();
            var createHandler = scope.ServiceProvider.GetRequiredService<CreateOpenIddictApplicationHandler>();
            var updateHandler = scope.ServiceProvider.GetRequiredService<UpdateOpenIddictApplicationHandler>();

            var createResult = await createHandler.Handle(new CreateOpenIddictApplicationCommand
            {
                ClientId = "update-client",
                DisplayName = "Original Client",
                ClientType = "confidential",
                RedirectUris = ["https://localhost/old-callback"],
                Permissions = ["ept"],
                RequirePkce = false
            }, CancellationToken.None);

            createResult.Success.Should().BeTrue();

            var application = await db.OpenIddictApplications.SingleAsync(item => item.ClientId == "update-client");

            var updateResult = await updateHandler.Handle(new UpdateOpenIddictApplicationCommand
            {
                Id = application.Id,
                ClientId = "updated-client",
                DisplayName = "Updated Client",
                ConsentType = "systematic",
                RedirectUris = ["https://localhost/new-callback"],
                PostLogoutRedirectUris = ["https://localhost/new-signout"],
                Permissions = ["ept", "email"],
                RequirePkce = true
            }, CancellationToken.None);

            updateResult.Success.Should().BeTrue();

            var updated = await db.OpenIddictApplications.SingleAsync(item => item.Id == application.Id);
            updated.ClientId.Should().Be("updated-client");
            updated.DisplayName.Should().Be("Updated Client");
            updated.ConsentType.Should().Be("systematic");
            updated.RedirectUris.Should().Contain("new-callback");
            updated.PostLogoutRedirectUris.Should().Contain("new-signout");
        }

        [Fact]
        public async Task DeleteOpenIddictApplication_ShouldRemoveApplicationAndRelatedEntities()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<IdentityAdmin.Infrastructure.Contexts.IdentityAdminDbContext>();
            var createHandler = scope.ServiceProvider.GetRequiredService<CreateOpenIddictApplicationHandler>();
            var deleteHandler = scope.ServiceProvider.GetRequiredService<DeleteOpenIddictApplicationHandler>();

            var createResult = await createHandler.Handle(new CreateOpenIddictApplicationCommand
            {
                ClientId = "delete-client",
                DisplayName = "Delete Client",
                ClientType = "confidential",
                Permissions = ["ept"],
                RequirePkce = false
            }, CancellationToken.None);

            createResult.Success.Should().BeTrue();

            var application = await db.OpenIddictApplications.SingleAsync(item => item.ClientId == "delete-client");
            var authorization = new OpenIddict.EntityFrameworkCore.Models.OpenIddictEntityFrameworkCoreAuthorization
            {
                Id = "auth-1",
                Status = "valid",
                Subject = "subject-1",
                Type = "permanent"
            };
            db.Entry(authorization).Property("ApplicationId").CurrentValue = application.Id;

            var token = new OpenIddict.EntityFrameworkCore.Models.OpenIddictEntityFrameworkCoreToken
            {
                Id = "token-1",
                Status = "valid",
                Subject = "subject-1",
                Type = "refresh_token"
            };
            db.Entry(token).Property("ApplicationId").CurrentValue = application.Id;
            db.Entry(token).Property("AuthorizationId").CurrentValue = authorization.Id;

            await db.OpenIddictAuthorizations.AddAsync(authorization);
            await db.OpenIddictTokens.AddAsync(token);
            await db.SaveChangesAsync();

            var deleteResult = await deleteHandler.Handle(new DeleteOpenIddictApplicationCommand { Id = application.Id }, CancellationToken.None);

            deleteResult.Success.Should().BeTrue();
            (await db.OpenIddictApplications.CountAsync(item => item.Id == application.Id)).Should().Be(0);
            (await db.OpenIddictAuthorizations.CountAsync()).Should().Be(0);
            (await db.OpenIddictTokens.CountAsync()).Should().Be(0);
        }
    }
}