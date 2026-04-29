using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Queries.GetUserProfile
{
    public class GetUserProfileHandler : IRequestHandler<GetUserProfileQuery, Result<GetUserProfileResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetUserProfileHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<GetUserProfileResponse>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            var userProfile = await _userManager.FindByIdAsync(request.Id);
            
            if (userProfile == null)
                return Result<GetUserProfileResponse>.Fail("User not found.");

            var response = new GetUserProfileResponse(
                userProfile.Id.ToString(),
                userProfile.UserName ?? string.Empty,
                userProfile.Email ?? string.Empty,
                userProfile.FirstName,
                userProfile.LastName,
                userProfile.AvatarUrl);

            return Result<GetUserProfileResponse>.Ok(response);


        }
    }
}
