using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Queries.GetUserDetails
{
    public class GetUserDetailsHandler : IRequestHandler<GetUserDetailsQuery, Result<GetUserDetailsResponse>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetUserDetailsHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<GetUserDetailsResponse>> Handle(GetUserDetailsQuery request, CancellationToken cancellationToken)
        {
            var user = await _dbContext.ApplicationUsers
                .SingleOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<GetUserDetailsResponse>.Fail(AppStrings.Errors.UserNotFound);


            var roleIds = await _dbContext.ApplicationRoles
                .Where(ar => _dbContext.Set<IdentityUserRole<Guid>>()
                    .Any(ur => ur.UserId == user.Id && ur.RoleId == ar.Id))
                .Select(ar => ar.Id)
                .Distinct()
                .ToListAsync(cancellationToken);

            var response = new GetUserDetailsResponse(
                user.Id,
                user.UserName ?? string.Empty,
                user.Email ?? string.Empty,
                user.FirstName ?? string.Empty,
                user.LastName ?? string.Empty,
                roleIds
            );

            return Result<GetUserDetailsResponse>.Ok(response);
        }
    }
}
