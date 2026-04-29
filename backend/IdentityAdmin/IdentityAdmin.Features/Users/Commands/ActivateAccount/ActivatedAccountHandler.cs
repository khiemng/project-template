using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.ActivateAccount
{
    public class ActivatedAccountHandler : IRequestHandler<ActivatedAccountCommand, IdentityResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public ActivatedAccountHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> Handle(ActivatedAccountCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = AppStrings.Errors.UserNotFound });

            return await _userManager.ConfirmEmailAsync(user, request.Token);
        }
    }
}
