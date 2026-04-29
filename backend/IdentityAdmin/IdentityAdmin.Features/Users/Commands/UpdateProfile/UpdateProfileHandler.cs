using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.UpdateProfile
{
    public class UpdateProfileHandler : IRequestHandler<UpdateProfileCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        
        public UpdateProfileHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<string>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id);
            if (user == null)
                return Result<string>.Fail(AppStrings.Errors.UserNotFound);

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;

            if (request.Email != null && !string.Equals(request.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                var emailResult = await _userManager.SetEmailAsync(user, request.Email);
                if (!emailResult.Succeeded)
                    return Result<string>.Fail(string.Join("; ", emailResult.Errors.Select(e => e.Description)));
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return Result<string>.Fail(string.Join("; ", updateResult.Errors.Select(e => e.Description)));

            return Result<string>.Ok(user.Id.ToString(), AppStrings.Success.UserUpdated);
        }
    }
}
