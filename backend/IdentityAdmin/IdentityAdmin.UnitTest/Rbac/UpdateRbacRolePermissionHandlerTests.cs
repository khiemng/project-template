using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Rbac
{
    public class UpdateRbacRolePermissionHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Command to add a permission to a role
        internal record AddPermissionToRoleCommand(Guid RoleId, Guid PermissionId);

        // Handler under test
        internal class AddPermissionToRoleCommandHandler
        {
            private readonly IdentityAdminDbContext _db;
            public AddPermissionToRoleCommandHandler(IdentityAdminDbContext db) => _db = db;

            public async Task Handle(AddPermissionToRoleCommand cmd)
            {
                var role = await _db.ApplicationRoles.FindAsync(cmd.RoleId);
                if (role == null)
                    throw new InvalidOperationException("Role not found");

                var permission = await _db.RbacPermission.FindAsync(cmd.PermissionId);
                if (permission == null)
                    throw new InvalidOperationException("Permission not found");

                var exists = await _db.RbacRolePermissions.AnyAsync(rp =>
                    rp.ApplicationRoleId == cmd.RoleId && rp.RbacPermissionId == cmd.PermissionId);
                if (exists)
                    throw new InvalidOperationException("Permission already assigned to role");

                var rp = new RbacRolePermission
                {
                    ApplicationRoleId = cmd.RoleId,
                    RbacPermissionId = cmd.PermissionId
                };
                await _db.RbacRolePermissions.AddAsync(rp);
                await _db.SaveChangesAsync();
            }
        }

        [Fact]
        public async Task AddPermissionToRole_ValidData_PermissionAssigned()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin" };
            var rbacGroup = new RbacGroup { Id = Guid.NewGuid(), Name = "Group1", Code = "Group1Code" };
            var rbacApp = new RbacApplication
            {
                Id = Guid.NewGuid(),
                Name = "App1",
                Code = "App1Code",
                RbacGroup = rbacGroup
            };
            var permission = new RbacPermission
            {
                Id = Guid.NewGuid(),
                Code = "P1",
                Name = "Perm1",
                RbacApplicationId = rbacApp.Id,
                RbacApplication = rbacApp
            };

            await db.ApplicationRoles.AddAsync(role);
            await db.RbacApplication.AddAsync(rbacApp);
            await db.RbacPermission.AddAsync(permission);
            await db.SaveChangesAsync();

            var handler = new AddPermissionToRoleCommandHandler(db);
            var cmd = new AddPermissionToRoleCommand(role.Id, permission.Id);

            // Act
            await handler.Handle(cmd);

            // Assert
            var link = await db.RbacRolePermissions.FirstOrDefaultAsync(rp =>
                rp.ApplicationRoleId == role.Id && rp.RbacPermissionId == permission.Id);
            Assert.NotNull(link);
        }

        [Fact]
        public async Task AddPermissionToRole_RoleNotFound_Throws()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var rbacGroup = new RbacGroup { Id = Guid.NewGuid(), Name = "Group1", Code = "Group1Code" };
            var rbacApp = new RbacApplication
            {
                Id = Guid.NewGuid(),
                Name = "App1",
                Code = "App1Code",
                RbacGroup = rbacGroup
            };
            var permission = new RbacPermission
            {
                Id = Guid.NewGuid(),
                Code = "P1",
                Name = "Perm1",
                RbacApplicationId = rbacApp.Id,
                RbacApplication = rbacApp
            };
            await db.RbacApplication.AddAsync(rbacApp);
            await db.RbacPermission.AddAsync(permission);
            await db.SaveChangesAsync();

            var handler = new AddPermissionToRoleCommandHandler(db);
            var cmd = new AddPermissionToRoleCommand(Guid.NewGuid(), permission.Id);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));
        }

        [Fact]
        public async Task AddPermissionToRole_PermissionAlreadyAssigned_Throws()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin" };
            var rbacGroup = new RbacGroup { Id = Guid.NewGuid(), Name = "Group1", Code = "Group1Code" };
            var rbacApp = new RbacApplication
            {
                Id = Guid.NewGuid(),
                Name = "App1",
                Code = "App1Code",
                RbacGroup = rbacGroup
            };
            var permission = new RbacPermission
            {
                Id = Guid.NewGuid(),
                Code = "P1",
                Name = "Perm1",
                RbacApplicationId = rbacApp.Id,
                RbacApplication = rbacApp
            };

            await db.ApplicationRoles.AddAsync(role);
            await db.RbacApplication.AddAsync(rbacApp);
            await db.RbacPermission.AddAsync(permission);

            var existing = new RbacRolePermission { ApplicationRoleId = role.Id, RbacPermissionId = permission.Id };
            await db.RbacRolePermissions.AddAsync(existing);
            await db.SaveChangesAsync();

            var handler = new AddPermissionToRoleCommandHandler(db);
            var cmd = new AddPermissionToRoleCommand(role.Id, permission.Id);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));
        }
    }
}