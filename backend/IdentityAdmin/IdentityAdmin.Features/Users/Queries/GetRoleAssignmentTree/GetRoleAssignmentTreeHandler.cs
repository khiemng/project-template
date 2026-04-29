using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityAdmin.Features.Users.Queries.GetRoleAssignmentTree
{
    public class GetRoleAssignmentTreeHandler : IRequestHandler<GetRoleAssignmentTreeQuery, Result<List<GetRoleAssignmentTreeResponse>>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetRoleAssignmentTreeHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<GetRoleAssignmentTreeResponse>>> Handle(GetRoleAssignmentTreeQuery request, CancellationToken cancellationToken)
        {
            // Load all groups, applications, roles, and permissions
            var groups = await _dbContext.RbacGroups.AsNoTracking().ToListAsync(cancellationToken);
            var apps = await _dbContext.RbacApplication.AsNoTracking().ToListAsync(cancellationToken);
            var roles = await _dbContext.ApplicationRoles
                .Include(r => r.RbacRolePermissions)
                    .ThenInclude(rp => rp.RbacPermission)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            // Build tree
            var result = new List<GetRoleAssignmentTreeResponse>();
            foreach (var group in groups)
            {
                var groupApps = apps.Where(a => a.RbacGroupId == group.Id).ToList();
                var appNodes = new List<GetRoleAssignmentTreeResponse>();

                foreach (var app in groupApps)
                {
                    // Roles that belong to this application (by naming convention)
                    var appRoles = roles.Where(r => r.Name != null && r.Name.StartsWith(app.Code)).ToList();
                    var roleNodes = new List<GetRoleAssignmentTreeResponse>();

                    foreach (var role in appRoles)
                    {
                        // Permissions for this role
                        var permissionNodes = role.RbacRolePermissions
                            .Where(rp => rp.RbacPermission != null)
                            .Select(rp =>
                            {
                                var permission = rp.RbacPermission!;
                                return new GetRoleAssignmentTreeResponse(
                                    $"permission_{permission.Id}",
                                    permission.Name,
                                    null,
                                    permission.Description // permission description
                                );
                            })
                            .ToList();

                        var roleNode = new GetRoleAssignmentTreeResponse(
                            $"role_{role.Id}",
                            role.Name ?? string.Empty,
                            permissionNodes,
                            role.Description // role description
                        );

                        roleNodes.Add(roleNode);
                    }

                    var appNode = new GetRoleAssignmentTreeResponse(
                        $"app_{app.Id}",
                        app.Name,
                        roleNodes,
                        null // description for app
                    );

                    appNodes.Add(appNode);
                }

                var groupNode = new GetRoleAssignmentTreeResponse(
                    $"group_{group.Id}",
                    group.Name,
                    appNodes,
                    null // description for group
                );

                result.Add(groupNode);
            }

            return Result<List<GetRoleAssignmentTreeResponse>>.Ok(result);
        }
    }
}
