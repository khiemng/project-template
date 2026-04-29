using IdentityAdmin.Features.Users.Services.Interfaces;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Services
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public UserPermissionService(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<string>> GetUserPermissionsAsync(Guid userId)
        {
            var permissions = await _dbContext.Set<IdentityUserRole<Guid>>()
                .Where(ur => ur.UserId == userId)
                .Join(_dbContext.ApplicationRoles,
                    ur => ur.RoleId,
                    r => r.Id,
                    (ur, r) => r)
                .Join(_dbContext.RbacRolePermissions,
                    r => r.Id,
                    rrp => rrp.ApplicationRoleId,
                    (r, rrp) => rrp)
                .Join(_dbContext.RbacPermission,
                    rrp => rrp.RbacPermissionId,
                    rp => rp.Id,
                    (rrp, rp) => rp)
                .Join(_dbContext.RbacApplication,
                    rp => rp.RbacApplicationId,
                    ra => ra.Id,
                    (rp, ra) => new { rp, ra })
                .Join(_dbContext.RbacGroups,
                    temp => temp.ra.RbacGroupId,
                    rg => rg.Id,
                    (temp, rg) => new
                    {
                        Key = rg.Code + "." + temp.ra.Code + "." + temp.rp.Code,
                        AppName = temp.ra.Name
                    })
                .OrderBy(x => x.AppName)
                .Select(x => x.Key)
                .Distinct()
                .ToListAsync();

            return permissions;
        }
    }
}