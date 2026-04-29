using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Applications.Queries.GetApplicationPermissions
{
    public class GetAccessPermissionsByApplicationIdHandler : IRequestHandler<GetAccessPermissionsByApplicationIdQuery, Result<List<GetAccessPermissionsByApplicationIdResponse>>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetAccessPermissionsByApplicationIdHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<GetAccessPermissionsByApplicationIdResponse>>> Handle(GetAccessPermissionsByApplicationIdQuery request, CancellationToken cancellationToken)
        {
            var applicationPermissions = await _dbContext.RbacPermission
                .Where(p => p.RbacApplicationId == request.ApplicationId!)
                .Select(p => new GetAccessPermissionsByApplicationIdResponse(p.Id, p.Code, p.Name))
                .AsNoTracking()
                .ToListAsync(cancellationToken: cancellationToken);

            return Result<List<GetAccessPermissionsByApplicationIdResponse>>.Ok(applicationPermissions);
        }
    }
}
