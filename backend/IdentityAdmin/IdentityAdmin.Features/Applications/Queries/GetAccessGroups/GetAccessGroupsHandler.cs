using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Applications.Queries.GetApplications
{
    public class GetAccessGroupsHandler : IRequestHandler<GetAccessGroupsQuery, Result<List<GetAccessGroupsResponse>>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetAccessGroupsHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<GetAccessGroupsResponse>>> Handle(GetAccessGroupsQuery request, CancellationToken cancellationToken)
        {
            var applications = await _dbContext.RbacGroups
                .Select(a => new GetAccessGroupsResponse(a.Id, a.Name, a.Code))
                .AsNoTracking()
                .ToListAsync(cancellationToken: cancellationToken);

            return Result<List<GetAccessGroupsResponse>>.Ok(applications);
        }
    }
}
