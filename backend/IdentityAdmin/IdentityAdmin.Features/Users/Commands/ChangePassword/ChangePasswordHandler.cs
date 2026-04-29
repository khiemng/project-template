using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.ChangePassword
{
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, IdentityResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ChangePasswordHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = AppStrings.Errors.UserNotFound });

            return await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        }
    }
}
