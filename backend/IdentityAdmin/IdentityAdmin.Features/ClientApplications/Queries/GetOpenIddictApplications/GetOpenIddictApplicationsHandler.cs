using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.Features.ClientApplications.Support;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplications
{
    public class GetOpenIddictApplicationsHandler : IRequestHandler<GetOpenIddictApplicationsQuery, Result<OpenIddictApplicationPageDto>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetOpenIddictApplicationsHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<OpenIddictApplicationPageDto>> Handle(GetOpenIddictApplicationsQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.OpenIddictApplications.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim();
                query = query.Where(application =>
                    (application.ClientId != null && application.ClientId.Contains(term)) ||
                    (application.DisplayName != null && application.DisplayName.Contains(term)));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(application => application.ClientId)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var response = new OpenIddictApplicationPageDto(
                items.Select(OpenIddictApplicationSerialization.ToListItem).ToArray(),
                request.Page,
                request.PageSize,
                totalCount);

            return Result<OpenIddictApplicationPageDto>.Ok(response);
        }
    }
}