using FluentAssertions;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Users.Commands.AddUser;
using IdentityAdmin.Features.Users.Commands.DeleteUser;
using IdentityAdmin.Features.Users.Commands.UpdateUser;
using IdentityAdmin.IntegrationTest.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityAdmin.IntegrationTest.Users
{
    public class UserManagementIntegrationTests
    {
        [Fact]
        public async Task AddUser_ShouldCreateUserAndQueuePasswordEmail()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var handler = scope.ServiceProvider.GetRequiredService<AddUserHandler>();
            var result = await handler.Handle(new AddUserCommand
            {
                UserName = "user.integration@example.com",
                Email = "user.integration@example.com",
                FirstName = "Integration",
                LastName = "User",
                AuthenticationType = "Local",
                RoleIds = []
            }, CancellationToken.None);

            result.Success.Should().BeTrue();

            var db = scope.ServiceProvider.GetRequiredService<IdentityAdmin.Infrastructure.Contexts.IdentityAdminDbContext>();
            (await db.ApplicationUsers.CountAsync()).Should().Be(1);
            (await db.OutboxMessages.CountAsync()).Should().Be(1);
        }

        [Fact]
        public async Task UpdateUser_ShouldUpdateFieldsAndReplaceRoles()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var updateHandler = scope.ServiceProvider.GetRequiredService<UpdateUserHandler>();
            var db = scope.ServiceProvider.GetRequiredService<IdentityAdmin.Infrastructure.Contexts.IdentityAdminDbContext>();

            var readerRole = new ApplicationRole { Name = "Reader", NormalizedName = "READER" };
            var editorRole = new ApplicationRole { Name = "Editor", NormalizedName = "EDITOR" };

            await roleManager.CreateAsync(readerRole);
            await roleManager.CreateAsync(editorRole);

            var user = new ApplicationUser
            {
                UserName = "update.integration@example.com",
                Email = "update.integration@example.com",
                FirstName = "Before",
                LastName = "User",
                AuthenticationType = "Local"
            };

            await userManager.CreateAsync(user);
            await userManager.AddToRoleAsync(user, readerRole.Name!);

            var result = await updateHandler.Handle(new UpdateUserCommand
            {
                Id = user.Id,
                Email = "updated.integration@example.com",
                FirstName = "After",
                LastName = "User",
                RoleIds = [editorRole.Id]
            }, CancellationToken.None);

            result.Success.Should().BeTrue();

            var updated = await db.ApplicationUsers.SingleAsync(item => item.Id == user.Id);
            updated.Email.Should().Be("updated.integration@example.com");
            updated.FirstName.Should().Be("After");
            updated.LastName.Should().Be("User");

            var roles = await userManager.GetRolesAsync(updated);
            roles.Should().ContainSingle().Which.Should().Be("Editor");
        }

        [Fact]
        public async Task DeleteUser_ShouldRemoveUser()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var deleteHandler = scope.ServiceProvider.GetRequiredService<DeleteUserHandler>();

            var user = new ApplicationUser
            {
                UserName = "delete.integration@example.com",
                Email = "delete.integration@example.com",
                FirstName = "Delete",
                LastName = "User",
                AuthenticationType = "Local"
            };

            await userManager.CreateAsync(user);

            var result = await deleteHandler.Handle(new DeleteUserCommand { Id = user.Id.ToString() }, CancellationToken.None);

            result.Success.Should().BeTrue();
            (await userManager.FindByIdAsync(user.Id.ToString())).Should().BeNull();
        }
    }
}