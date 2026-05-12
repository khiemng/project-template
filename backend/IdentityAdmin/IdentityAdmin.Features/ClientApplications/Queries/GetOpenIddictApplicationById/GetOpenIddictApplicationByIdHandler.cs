using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.Features.ClientApplications.Support;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplicationById
{
    public class GetOpenIddictApplicationByIdHandler : IRequestHandler<GetOpenIddictApplicationByIdQuery, Result<OpenIddictApplicationDetailDto>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetOpenIddictApplicationByIdHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<OpenIddictApplicationDetailDto>> Handle(GetOpenIddictApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            var application = await _dbContext.OpenIddictApplications
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (application == null)
            {
                return Result<OpenIddictApplicationDetailDto>.Fail("OpenIddict application not found.");
            }

            return Result<OpenIddictApplicationDetailDto>.Ok(OpenIddictApplicationSerialization.ToDetail(application));
        }
    }
}