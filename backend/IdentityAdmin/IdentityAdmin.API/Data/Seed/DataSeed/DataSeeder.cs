using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.API.Data.Seed.DataSeed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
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
                new RbacGroup { Code = "System", Name = "System", Description = "System Group" },
                new RbacGroup { Code = "ProductCommunication", Name = "Product Communication", Description = "Product Communication Group" }
            };

            foreach (var g in rbacGroups)
                if (!await db.RbacGroups.AnyAsync(x => x.Code == g.Code))
                    db.RbacGroups.Add(g);
            await db.SaveChangesAsync();

            // -------------------------------
            // 2️ Seed Applications
            // -------------------------------
            var systemGroup = await db.RbacGroups.FirstAsync(g => g.Code == "System");
            var prodCommGroup = await db.RbacGroups.FirstAsync(g => g.Code == "ProductCommunication");

            await EnsureApplicationAsync(
                db,
                code: "UserManagement",
                name: "User Management",
                group: systemGroup);
            await EnsureApplicationAsync(
                db,
                code: "ClientAppsManagement",
                name: "Client Apps Management",
                group: systemGroup);
            await EnsureApplicationAsync(
                db,
                code: "BugReport",
                name: "BugReport",
                group: prodCommGroup);
            await EnsureApplicationAsync(
                db,
                code: "Changelog",
                name: "Changelog",
                group: prodCommGroup);

            await db.SaveChangesAsync();

            // -------------------------------
            // 3️ Seed Permissions
            // -------------------------------
            var apps = await db.RbacApplication.Include(a => a.RbacGroup).ToListAsync();
            var appDict = apps.ToDictionary(a => a.Code, a => a);

            var rbacPermissions = new[]
            {
                new RbacPermission { Code = "Read", Name = "BugReport.Read", Description = "Read bug reports", RbacApplicationId = appDict["BugReport"].Id, RbacApplication = appDict["BugReport"] },
                new RbacPermission { Code = "Write", Name = "BugReport.Write", Description = "Write bug reports", RbacApplicationId = appDict["BugReport"].Id, RbacApplication = appDict["BugReport"] },
                new RbacPermission { Code = "Delete", Name = "BugReport.Delete", Description = "Delete bug reports", RbacApplicationId = appDict["BugReport"].Id, RbacApplication = appDict["BugReport"] },
                new RbacPermission { Code = "Assign", Name = "BugReport.Assign", Description = "Assign bug to somebody", RbacApplicationId = appDict["BugReport"].Id, RbacApplication = appDict["BugReport"] },
                new RbacPermission { Code = "Close", Name = "BugReport.Close", Description = "Close bug reports", RbacApplicationId = appDict["BugReport"].Id, RbacApplication = appDict["BugReport"] },
                new RbacPermission { Code = "ReOpen", Name = "BugReport.ReOpen", Description = "ReOpen bug reports", RbacApplicationId = appDict["BugReport"].Id, RbacApplication = appDict["BugReport"] },

                new RbacPermission { Code = "Read", Name = "Changelog.Read", Description = "Read changelogs", RbacApplicationId = appDict["Changelog"].Id, RbacApplication = appDict["Changelog"] },
                new RbacPermission { Code = "Write", Name = "Changelog.Write", Description = "Create or Update changelogs", RbacApplicationId = appDict["Changelog"].Id, RbacApplication = appDict["Changelog"] },
                new RbacPermission { Code = "Delete", Name = "Changelog.Delete", Description = "Delete changelogs", RbacApplicationId = appDict["Changelog"].Id, RbacApplication = appDict["Changelog"] },
                new RbacPermission { Code = "Approve", Name = "Changelog.Approve", Description = "Allow pushlish changelogs", RbacApplicationId = appDict["Changelog"].Id, RbacApplication = appDict["Changelog"] },

                new RbacPermission { Code = "Read", Name = "User.Read", Description = "Read users", RbacApplicationId = appDict["UserManagement"].Id, RbacApplication = appDict["UserManagement"] },
                new RbacPermission { Code = "Write", Name = "User.Write", Description = "Write users", RbacApplicationId = appDict["UserManagement"].Id, RbacApplication = appDict["UserManagement"] },
                new RbacPermission { Code = "Delete", Name = "User.Delete", Description = "Delete users", RbacApplicationId = appDict["UserManagement"].Id, RbacApplication = appDict["UserManagement"] },

                new RbacPermission { Code = "Read", Name = "ClientAppsManagement.Read", Description = "Read client applications", RbacApplicationId = appDict["ClientAppsManagement"].Id, RbacApplication = appDict["ClientAppsManagement"] },
                new RbacPermission { Code = "Write", Name = "ClientAppsManagement.Write", Description = "Create or update client applications", RbacApplicationId = appDict["ClientAppsManagement"].Id, RbacApplication = appDict["ClientAppsManagement"] },
                new RbacPermission { Code = "Delete", Name = "ClientAppsManagement.Delete", Description = "Delete client applications", RbacApplicationId = appDict["ClientAppsManagement"].Id, RbacApplication = appDict["ClientAppsManagement"] }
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
                { "UserManagement_Operator", "Can view and edit users, but with limited permissions" },
                { "ClientAppsManagement_Admin", "Full access to client application management" },
                { "ClientAppsManagement_Operator", "Can view and edit client applications, but with limited permissions" },
                { "BugReport_Admin", "Full access to bug report management" },
                { "BugReport_Reporter", "Can create and view bug reports" },
                { "BugReport_Support", "Can view, assign, and close bug reports" },
                { "Changelog_Admin", "Full access to changelog management" },
                { "Changelog_Editor", "Can create and edit changelogs" },
                { "Changelog_Viewer", "Can view changelogs only" },
            };

            await EnsureRoleAsync(roleManager, "UserManagement_Admin", roleNamesWithDescriptions["UserManagement_Admin"]);
            await EnsureRoleAsync(roleManager, "UserManagement_Operator", roleNamesWithDescriptions["UserManagement_Operator"]);
            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Admin", roleNamesWithDescriptions["ClientAppsManagement_Admin"], "ClientManagement_Admin");
            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Operator", roleNamesWithDescriptions["ClientAppsManagement_Operator"], "ClientManagement_Operator");
            await EnsureRoleAsync(roleManager, "BugReport_Admin", roleNamesWithDescriptions["BugReport_Admin"]);
            await EnsureRoleAsync(roleManager, "BugReport_Reporter", roleNamesWithDescriptions["BugReport_Reporter"]);
            await EnsureRoleAsync(roleManager, "BugReport_Support", roleNamesWithDescriptions["BugReport_Support"]);
            await EnsureRoleAsync(roleManager, "Changelog_Admin", roleNamesWithDescriptions["Changelog_Admin"]);
            await EnsureRoleAsync(roleManager, "Changelog_Editor", roleNamesWithDescriptions["Changelog_Editor"]);
            await EnsureRoleAsync(roleManager, "Changelog_Viewer", roleNamesWithDescriptions["Changelog_Viewer"]);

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
                ["UserManagement_Operator"] = new[] { "User.Read", "User.Write" },

                // Client Apps Management
                ["ClientAppsManagement_Admin"] = new[]
                {
                    "ClientAppsManagement.Read",
                    "ClientAppsManagement.Write",
                    "ClientAppsManagement.Delete"
                },
                ["ClientAppsManagement_Operator"] = new[]
                {
                    "ClientAppsManagement.Read",
                    "ClientAppsManagement.Write"
                },

                // Bug Report
                ["BugReport_Admin"] = new[] { "BugReport.Read", "BugReport.Write", "BugReport.Delete", "BugReport.Assign", "BugReport.Close", "BugReport.ReOpen" },
                ["BugReport_Reporter"] = new[] { "BugReport.Read", "BugReport.Write" },
                ["BugReport_Support"] = new[] { "BugReport.Read", "BugReport.Assign", "BugReport.Close" },

                // Changelog
                ["Changelog_Admin"] = new[] { "Changelog.Read", "Changelog.Write", "Changelog.Delete", "Changelog.Approve" },
                ["Changelog_Editor"] = new[] { "Changelog.Read", "Changelog.Write" },
                ["Changelog_Viewer"] = new[] { "Changelog.Read" }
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
            var adminEmail = "admin@domain.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "User",
                    AuthenticationType = "Local"
                };
                var result = await userManager.CreateAsync(adminUser, "Secret@123");
                if (!result.Succeeded)
                    throw new Exception("Failed to create admin user: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            //if (!await userManager.IsInRoleAsync(adminUser, "SystemAdmin"))
            //    await userManager.AddToRoleAsync(adminUser, "SystemAdmin");

            // Ensure admin user is in all roles
            foreach (var roleName in roleNamesWithDescriptions.Keys)
            {
                if (!await userManager.IsInRoleAsync(adminUser, roleName))
                {
                    await userManager.AddToRoleAsync(adminUser, roleName);
                }
            }

            await db.SaveChangesAsync();

            logger.LogInformation("Data seeding completed successfully!");
        }

        private static async Task EnsureApplicationAsync(
            IIdentityAdminDbContext db,
            string code,
            string name,
            RbacGroup group,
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
    }
}
