using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.GeneratePassword
{
    public class GeneratePasswordHandler : IRequestHandler<GeneratePasswordCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GeneratePasswordHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<string>> Handle(GeneratePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(request.EmailOrUsername);

            if (user == null && request.EmailOrUsername.Contains('@'))
                user = await _userManager.FindByEmailAsync(request.EmailOrUsername);

            if (user == null)
                throw new Exception(AppStrings.Errors.UserNotFound);

            var result = await _userManager.GeneratePasswordResetTokenAsync(user);
            
            return Result<string>.Ok(result);
        }
    }
}
