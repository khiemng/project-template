using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Queries.GetAllUsers
{
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, Result<List<GetAllUsersResponse>>>
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public GetAllUsersHandler(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<GetAllUsersResponse>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _dbContext.ApplicationUsers
                .Select(user => new GetAllUsersResponse(
                    user.Id.ToString(),
                    user.UserName ?? string.Empty,
                    user.Email ?? string.Empty,
                    user.FirstName,
                    user.LastName,
                    user.AvatarUrl,
                    user.AuthenticationType,
                    user.EmailConfirmed
                ))
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return Result<List<GetAllUsersResponse>>.Ok(users);
        }
    }
}
