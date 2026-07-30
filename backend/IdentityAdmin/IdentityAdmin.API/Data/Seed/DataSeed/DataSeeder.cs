using System.Data;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.API.Models;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace IdentityAdmin.API.Data.Seed.DataSeed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, SeedOptions seedOptions, ILogger logger)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var db = scope.ServiceProvider.GetRequiredService<IIdentityAdminDbContext>();
            var hostEnvironment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();

            await SeedDefaultAdminAsync(userManager, seedOptions.DefaultAdmin);

            logger.LogInformation("Data seeding completed successfully!");
        }

        private static async Task SeedDefaultAdminAsync(
            UserManager<ApplicationUser> userManager,
            DefaultAdminOptions adminOptions)
        {
            var adminId = adminOptions.Id;
            var adminUserName = adminOptions.UserName;
            var adminEmail = adminOptions.Email;
            var adminFirstName = adminOptions.FirstName;
            var adminLastName = adminOptions.LastName;
            var adminAuthenticationType = adminOptions.AuthenticationType;
            var adminPassword = adminOptions.Password;

            var adminUser = await userManager.FindByEmailAsync(adminEmail)
                ?? await userManager.FindByNameAsync(adminUserName);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    Id = adminId,
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = adminFirstName,
                    LastName = adminLastName,
                    AuthenticationType = adminAuthenticationType
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (!createResult.Succeeded)
                    throw new Exception("Failed to create admin user: " + string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }
            else
            {
                adminUser.UserName = adminUserName;
                adminUser.Email = adminEmail;
                adminUser.EmailConfirmed = true;
                adminUser.FirstName = adminFirstName;
                adminUser.LastName = adminLastName;
                adminUser.AuthenticationType = adminAuthenticationType;

                var updateResult = await userManager.UpdateAsync(adminUser);
                if (!updateResult.Succeeded)
                    throw new Exception("Failed to update admin user: " + string.Join(", ", updateResult.Errors.Select(e => e.Description)));

                if (!await userManager.CheckPasswordAsync(adminUser, adminPassword))
                {
                    var resetToken = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                    var resetPasswordResult = await userManager.ResetPasswordAsync(adminUser, resetToken, adminPassword);

                    if (!resetPasswordResult.Succeeded)
                        throw new Exception("Failed to reset admin password: " + string.Join(", ", resetPasswordResult.Errors.Select(e => e.Description)));
                }
            }

            await EnsureUserIsUnlockedAsync(userManager, adminUser);

            await EnsureUserHasOnlyRolesAsync(userManager, adminUser, adminOptions.Roles);
        }


        private static async Task EnsureUserHasOnlyRolesAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            IEnumerable<string> desiredRoles)
        {
            var targetRoles = desiredRoles
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var currentRoles = await userManager.GetRolesAsync(user);

            var rolesToAdd = targetRoles
                .Except(currentRoles, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (rolesToAdd.Length > 0)
            {
                var addResult = await userManager.AddToRolesAsync(user, rolesToAdd);
                if (!addResult.Succeeded)
                    throw new Exception("Failed to add roles to user: " + string.Join(", ", addResult.Errors.Select(e => e.Description)));
            }

            var rolesToRemove = currentRoles
                .Except(targetRoles, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (rolesToRemove.Length > 0)
            {
                var removeResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
                if (!removeResult.Succeeded)
                    throw new Exception("Failed to remove roles from user: " + string.Join(", ", removeResult.Errors.Select(e => e.Description)));
            }
        }

        private static async Task EnsureUserIsUnlockedAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user)
        {
            var unlockResult = await userManager.SetLockoutEndDateAsync(user, null);
            if (!unlockResult.Succeeded)
                throw new Exception("Failed to unlock user: " + string.Join(", ", unlockResult.Errors.Select(e => e.Description)));

            var resetAccessFailedCountResult = await userManager.ResetAccessFailedCountAsync(user);
            if (!resetAccessFailedCountResult.Succeeded)
                throw new Exception("Failed to reset access failed count: " + string.Join(", ", resetAccessFailedCountResult.Errors.Select(e => e.Description)));
        }
    }
}
