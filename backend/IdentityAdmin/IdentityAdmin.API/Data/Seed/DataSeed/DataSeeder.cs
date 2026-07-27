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
                group: systemGroup);
            await EnsureApplicationAsync(
                db,
                code: "ClientAppsManagement",
                name: "Client Apps Management",
                group: systemGroup);

            await db.SaveChangesAsync();

            // -------------------------------
            // 3️ Seed Permissions
            // -------------------------------
            var apps = await db.RbacApplication.Include(a => a.RbacGroup).ToListAsync();
            var appDict = apps.ToDictionary(a => a.Code, a => a);

            var rbacPermissions = new[]
            {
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
                { "UserManagement_Editor", "Can view and edit users" },
                { "UserManagement_Viewer", "Can view users" },
                { "ClientAppsManagement_Admin", "Full access to client application management" },
                { "ClientAppsManagement_Editor", "Can view and edit client applications" },
                { "ClientAppsManagement_Viewer", "Can view client applications" },
            };

            await EnsureRoleAsync(roleManager, "UserManagement_Admin", roleNamesWithDescriptions["UserManagement_Admin"]);
            await EnsureRoleAsync(roleManager, "UserManagement_Editor", roleNamesWithDescriptions["UserManagement_Editor"]);
            await EnsureRoleAsync(roleManager, "UserManagement_Viewer", roleNamesWithDescriptions["UserManagement_Viewer"]);

            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Admin", roleNamesWithDescriptions["ClientAppsManagement_Admin"], "ClientManagement_Admin");
            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Editor", roleNamesWithDescriptions["ClientAppsManagement_Editor"], "ClientManagement_Editor");
            await EnsureRoleAsync(roleManager, "ClientAppsManagement_Viewer", roleNamesWithDescriptions["ClientAppsManagement_Viewer"], "ClientManagement_Viewer");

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
