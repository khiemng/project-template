using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Applications.Queries.GetApplicationRolesByApplicationId
{
    public class GetAccessApplicationsByGroupIdHandler : IRequestHandler<GetAccessApplicationsByGroupIdQuery, Result<List<GetAccessApplicationsByGroupIdResponse>>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetAccessApplicationsByGroupIdHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<GetAccessApplicationsByGroupIdResponse>>> Handle(GetAccessApplicationsByGroupIdQuery request, CancellationToken cancellationToken)
        {
            var applicationRoles = await _dbContext.RbacApplication
                .Where(r => r.RbacGroupId == request.GroupId)
                .Select(r => new GetAccessApplicationsByGroupIdResponse(r.Id, r.Code, r.Name, r.RbacGroupId))
                .AsNoTracking()
                .ToListAsync(cancellationToken: cancellationToken);

            return Result<List<GetAccessApplicationsByGroupIdResponse>>.Ok(applicationRoles);
        }
    }
}