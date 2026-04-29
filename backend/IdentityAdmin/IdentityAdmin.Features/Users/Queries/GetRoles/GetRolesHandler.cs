using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Queries.GetRoles
{
    public class GetRolesHandler : IRequestHandler<GetRolesQuery, Result<List<GetRolesResponse>>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetRolesHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<GetRolesResponse>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            var roles = await _dbContext.ApplicationRoles
                .Select(r => new GetRolesResponse
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description
                })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return Result<List<GetRolesResponse>>.Ok(roles);
        }
    }
}
