using IdentityAdmin.Features.Users.Services.Interfaces;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Queries.GetUserById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, Result<GetUserByIdResponse>>
    {
        private readonly IIdentityAdminDbContext _dbContext;
        private readonly IUserPermissionService _userPermissionService;

        public GetUserByIdHandler(
            IIdentityAdminDbContext dbContext,
            IUserPermissionService userPermissionService)
        {
            _dbContext = dbContext;
            _userPermissionService = userPermissionService;
        }

        public async Task<Result<GetUserByIdResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _dbContext.ApplicationUsers
                .SingleOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<GetUserByIdResponse>.Fail(AppStrings.Errors.UserNotFound);

            var response = new GetUserByIdResponse(
                user.Id,
                user.UserName ?? string.Empty,
                user.Email ?? string.Empty,
                user.FirstName ?? string.Empty,
                user.LastName ?? string.Empty,
                user.AvatarUrl ?? string.Empty,
                (user.FirstName ?? string.Empty) + " " + (user.LastName ?? string.Empty),
                user.AuthenticationType,
                await _userPermissionService.GetUserPermissionsAsync(user.Id)
            );

            return Result<GetUserByIdResponse>.Ok(response);
        }
    }
}
