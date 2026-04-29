using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.UpdateUserAvatar
{
    public class UpdateUserAvatarHandler : IRequestHandler<UpdateUserAvatarCommand, IdentityResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UpdateUserAvatarHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> Handle(UpdateUserAvatarCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id);

            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = AppStrings.Errors.UserNotFound });

            user.AvatarUrl = request.AvatarUrl;

            return await _userManager.UpdateAsync(user);
        }
    }
}
