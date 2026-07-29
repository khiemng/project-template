using IdentityAdmin.Domain.Users;
using IdentityAdmin.API.Models;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.API.Data.Seed.DataSeed
{
    public static class DataSeeder
    {
        private static class SeedIds
        {
            public static readonly Guid SystemGroup = Guid.Parse("11111111-1111-1111-1111-111111111101");
            public static readonly Guid UserManagementApplication = Guid.Parse("11111111-1111-1111-1111-111111111102");
            public static readonly Guid ClientAppsManagementApplication = Guid.Parse("11111111-1111-1111-1111-111111111103");

            public static readonly Guid UserReadPermission = Guid.Parse("11111111-1111-1111-1111-111111111201");
            public static readonly Guid UserWritePermission = Guid.Parse("11111111-1111-1111-1111-111111111202");
            public static readonly Guid UserDeletePermission = Guid.Parse("11111111-1111-1111-1111-111111111203");
            public static readonly Guid ClientReadPermission = Guid.Parse("11111111-1111-1111-1111-111111111204");
            public static readonly Guid ClientWritePermission = Guid.Parse("11111111-1111-1111-1111-111111111205");
            public static readonly Guid ClientDeletePermission = Guid.Parse("11111111-1111-1111-1111-111111111206");

            public static readonly Guid UserManagementAdminRole = Guid.Parse("11111111-1111-1111-1111-111111111301");
            public static readonly Guid UserManagementEditorRole = Guid.Parse("11111111-1111-1111-1111-111111111302");
            public static readonly Guid UserManagementViewerRole = Guid.Parse("11111111-1111-1111-1111-111111111303");
            public static readonly Guid ClientAppsManagementAdminRole = Guid.Parse("11111111-1111-1111-1111-111111111304");
            public static readonly Guid ClientAppsManagementEditorRole = Guid.Parse("11111111-1111-1111-1111-111111111305");
            public static readonly Guid ClientAppsManagementViewerRole = Guid.Parse("11111111-1111-1111-1111-111111111306");
        }

        public static async Task SeedAsync(IServiceProvider services, SeedOptions seedOptions, ILogger logger)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var db = scope.ServiceProvider.GetRequiredService<IIdentityAdminDbContext>();

            // -------------------------------
            // 1️ Seed RBAC Groups
            // -------------------------------
            var rbacGroups = new[]
            {
                new RbacGroup { Id = SeedIds.SystemGroup, Code = "System", Name = "System", Description = "System Group" },
            };

            foreach (var g in rbacGroups)
                if (!await db.RbacGroups.AnyAsync(x => x.Code == g.Code))
                    db.RbacGroups.Add(g);
            await db.SaveChangesAsync();

            // -------------------------------
            // 2️ Seed Applications
            // -------------------------------
            var systemGroup = await db.RbacGroups.FirstAsync(g => g.Code == "System");

            await EnsureApplicationAsync(
                db,
                code: "UserManagement",
                name: "User Management",
                group: systemGroup,
                seedId: SeedIds.UserManagementApplication);
            await EnsureApplicationAsync(
                db,
                code: "ClientAppsManagement",
                name: "Client Apps Management",
                group: systemGroup,
                seedId: SeedIds.ClientAppsManagementApplication);

            await db.SaveChangesAsync();

            // -------------------------------
            // 3️ Seed Permissions
            // -------------------------------
            var apps = await db.RbacApplication.Include(a => a.RbacGroup).ToListAsync();
            var appDict = apps.ToDictionary(a => a.Code, a => a);

            var rbacPermissions = new[]
            {
                new RbacPermission { Id = SeedIds.UserReadPermission, Code = "Read", Name = "User.Read", Description = "Read users", RbacApplicationId = appDict["UserManagement"].Id, RbacApplication = appDict["UserManagement"] },
                new RbacPermission { Id = SeedIds.UserWritePermission, Code = "Write", Name = "User.Write", Description = "Write users", RbacApplicationId = appDict["UserManagement"].Id, RbacApplication = appDict["UserManagement"] },
                new RbacPermission { Id = SeedIds.UserDeletePermission, Code = "Delete", Name = "User.Delete", Description = "Delete users", RbacApplicationId = appDict["UserManagement"].Id, RbacApplication = appDict["UserManagement"] },

                new RbacPermission { Id = SeedIds.ClientReadPermission, Code = "Read", Name = "ClientAppsManagement.Read", Description = "Read client applications", RbacApplicationId = appDict["ClientAppsManagement"].Id, RbacApplication = appDict["ClientAppsManagement"] },
                new RbacPermission { Id = SeedIds.ClientWritePermission, Code = "Write", Name = "ClientAppsManagement.Write", Description = "Create or update client applications", RbacApplicationId = appDict["ClientAppsManagement"].Id, RbacApplication = appDict["ClientAppsManagement"] },
                new RbacPermission { Id = SeedIds.ClientDeletePermission, Code = "Delete", Name = "ClientAppsManagement.Delete", Description = "Delete client applications", RbacApplicationId = appDict["ClientAppsManagement"].Id, RbacApplication = appDict["ClientAppsManagement"] }
            };

            foreach (var perm in rbacPermissions)
            {
                var existingPermission = await db.RbacPermission
                    .Include(x => x.RbacApplication)
                    .Where(x => x.Name == perm.Name && x.RbacApplicationId == perm.RbacApplicationId)
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                if (existingPermission == null)
                {
                    existingPermission = await db.RbacPermission
                        .Include(x => x.RbacApplication)
                        .Where(x =>
                            x.RbacApplicationId == perm.RbacApplicationId
                            && x.Code == perm.Code)
                        .OrderBy(x => x.Id)
                        .FirstOrDefaultAsync();
                }

                if (existingPermission == null && perm.Name.StartsWith("ClientAppsManagement.", StringComparison.Ordinal))
                {
                    var legacyPermissionName = GetLegacyClientApplicationPermissionName(perm.Name);

                    existingPermission = await db.RbacPermission
                        .Include(x => x.RbacApplication)
                        .Where(x =>
                            x.Name == legacyPermissionName
                            || (x.Code == perm.Code && x.RbacApplication.Code == "ApplicationManagement"))
                        .OrderBy(x => x.Id)
                        .FirstOrDefaultAsync();
                }

                if (existingPermission == null)
                {
                    db.RbacPermission.Add(perm);
                    continue;
                }

                existingPermission.Code = perm.Code;
                existingPermission.Name = perm.Name;
                existingPermission.Description = perm.Description;
                existingPermission.RbacApplicationId = perm.RbacApplicationId;
                existingPermission.RbacApplication = perm.RbacApplication;
            }
            await db.SaveChangesAsync(); // save before building dict

            var permDict = (await db.RbacPermission.ToListAsync())
                .GroupBy(p => p.Name)
                .ToDictionary(g => g.Key, g => g.OrderBy(p => p.Id).First());

            // -------------------------------
            // 4️ Seed Roles
            // -------------------------------
            var roleNamesWithDescriptions = new Dictionary<string, string>
            {
                { "UserManagement_Admin", "Full access to user management features" },
                { "UserManagement_Editor", "Can view and edit users" },
                { "UserManagement_Viewer", "Can view users" },
                { "ClientAppsManagement_Admin", "Full access to client application management" },
                { "ClientAppsManagement_Editor", "Can view and edit client applications" },
                { "ClientAppsManagement_Viewer", "Can view client applications" },
            };

            await EnsureRoleAsync(roleManager, "UserManagement_Admin", roleNamesWithDescriptions["UserManagement_Admin"], seedId: SeedIds.UserManagementAdminRole);
            await EnsureRoleAsync(roleManager, "UserManagement_Editor", roleNamesWithDescriptions["UserManagement_Editor"], seedId: SeedIds.UserManagementEditorRole);
            await EnsureRoleAsync(roleManager, "UserManagement_Viewer", roleNamesWithDescriptions["UserManagement_Viewer"], seedId: SeedIds.UserManagementViewerRole);

            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Admin", roleNamesWithDescriptions["ClientAppsManagement_Admin"], SeedIds.ClientAppsManagementAdminRole, "ClientManagement_Admin");
            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Editor", roleNamesWithDescriptions["ClientAppsManagement_Editor"], SeedIds.ClientAppsManagementEditorRole, "ClientManagement_Editor");
            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Viewer", roleNamesWithDescriptions["ClientAppsManagement_Viewer"], SeedIds.ClientAppsManagementViewerRole, "ClientManagement_Viewer");

            var roleDict = (await db.ApplicationRoles.ToListAsync())
                .Where(r => r.Name != null && roleNamesWithDescriptions.ContainsKey(r.Name))
                .ToDictionary(r => r.Name!, r => r);

            // -------------------------------
            // 5️ Seed Role-Permissions
            // -------------------------------
            // Mapping of roles to their permissions
            var rolePermissionMap = new Dictionary<string, string[]>
            {
                // User Management
                ["UserManagement_Admin"] = new[] { "User.Read", "User.Write", "User.Delete" },
                ["UserManagement_Editor"] = new[] { "User.Read", "User.Write" },
                ["UserManagement_Viewer"] = new[] { "User.Read" },

                // Client Apps Management
                ["ClientAppsManagement_Admin"] = new[]
                {
                    "ClientAppsManagement.Read",
                    "ClientAppsManagement.Write",
                    "ClientAppsManagement.Delete"
                },
                ["ClientAppsManagement_Editor"] = new[]
                {
                    "ClientAppsManagement.Read",
                    "ClientAppsManagement.Write"
                },
                ["ClientAppsManagement_Viewer"] = new[]
                {
                    "ClientAppsManagement.Read",
                }
            };

            var rbacRolePermissions = new List<RbacRolePermission>();

            foreach (var kvp in rolePermissionMap)
            {
                if (!roleDict.TryGetValue(kvp.Key, out var role))
                    continue;

                foreach (var permName in kvp.Value)
                {
                    if (!permDict.TryGetValue(permName, out var perm))
                        continue;

                    rbacRolePermissions.Add(new RbacRolePermission
                    {
                        ApplicationRoleId = role.Id,
                        RbacPermissionId = perm.Id
                    });
                }
            }

            // Add RolePermissions safely
            foreach (var rp in rbacRolePermissions)
            {
                if (!await db.RbacRolePermissions.AnyAsync(x => x.ApplicationRoleId == rp.ApplicationRoleId && x.RbacPermissionId == rp.RbacPermissionId))
                    db.RbacRolePermissions.Add(rp);
            }
            await db.SaveChangesAsync();

            // -------------------------------
            // 6️ Seed Admin User
            // -------------------------------
            var adminOptions = seedOptions.DefaultAdmin;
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

            await db.SaveChangesAsync();

            logger.LogInformation("Data seeding completed successfully!");
        }

        private static async Task EnsureApplicationAsync(
            IIdentityAdminDbContext db,
            string code,
            string name,
            RbacGroup group,
            Guid seedId,
            params string[] legacyCodes)
        {
            var allCodes = new[] { code }.Concat(legacyCodes).ToArray();
            var existingApplications = await db.RbacApplication
                .Where(x => allCodes.Contains(x.Code))
                .OrderBy(x => x.Code == code ? 0 : 1)
                .ThenBy(x => x.Id)
                .ToListAsync();

            var existingApplication = existingApplications.FirstOrDefault();

            if (existingApplication == null)
            {
                db.RbacApplication.Add(new RbacApplication
                {
                    Id = seedId,
                    Code = code,
                    Name = name,
                    RbacGroupId = group.Id,
                    RbacGroup = group
                });

                return;
            }

            existingApplication.Code = code;
            existingApplication.Name = name;
            existingApplication.RbacGroupId = group.Id;
            existingApplication.RbacGroup = group;
        }

        private static string GetLegacyClientApplicationPermissionName(string permissionName)
        {
            return permissionName.Replace("ClientAppsManagement.", "System.ApplicationManagement.", StringComparison.Ordinal);
        }

        private static async Task EnsureRoleAsync(
            RoleManager<ApplicationRole> roleManager,
            string roleName,
            string description,
            Guid seedId,
            params string[] legacyRoleNames)
        {
            var existingRole = await roleManager.FindByNameAsync(roleName);

            foreach (var legacyRoleName in legacyRoleNames)
            {
                existingRole ??= await roleManager.FindByNameAsync(legacyRoleName);
            }

            if (existingRole == null)
            {
                await roleManager.CreateAsync(new ApplicationRole
                {
                    Id = seedId,
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant(),
                    Description = description
                });

                return;
            }

            existingRole.Name = roleName;
            existingRole.NormalizedName = roleName.ToUpperInvariant();
            existingRole.Description = description;

            await roleManager.UpdateAsync(existingRole);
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
