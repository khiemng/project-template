using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.ValidateUser
{
    public class ValidateUserHandler : IRequestHandler<ValidateUserCommand, Result<Guid>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ValidateUserHandler(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Result<Guid>> Handle(ValidateUserCommand request, CancellationToken cancellationToken)
        {
            ApplicationUser? user = await _userManager.FindByNameAsync(request.UsernameOrEmail);
            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(request.UsernameOrEmail);
            }

            if (user == null)
            {
                return Result<Guid>.Fail(AppStrings.Errors.LoginFailed);
            }

            var passwordCheck = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);

            if (!passwordCheck.Succeeded)
            {
                if (passwordCheck.IsLockedOut)
                {
                    return Result<Guid>.Fail(AppStrings.Errors.UserLockedOut);
                }
                if (passwordCheck.IsNotAllowed)
                {
                    return Result<Guid>.Fail(AppStrings.Errors.LoginNotAllowed);
                }
                if (passwordCheck.RequiresTwoFactor)
                {
                    return Result<Guid>.Fail(AppStrings.Errors.RequiresTwoFactor);
                }

                return Result<Guid>.Fail(AppStrings.Errors.LoginFailed);
            }

            return Result<Guid>.Ok(user.Id);
        }
    }
}
