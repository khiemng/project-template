using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace IdentityAdmin.Features.Users.Commands.ResetPassword
{
    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, IdentityResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ResetPasswordHandler> _logger;

        public ResetPasswordHandler(
            UserManager<ApplicationUser> userManager,
            ILogger<ResetPasswordHandler> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IdentityResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Reset password started. EmailOrUsername: {EmailOrUsername}, TokenLength: {TokenLength}, NewPasswordLength: {NewPasswordLength}",
                request.EmailOrUsername,
                request.Token?.Length ?? 0,
                request.NewPassword?.Length ?? 0);

            var user = await _userManager.FindByNameAsync(request.EmailOrUsername);
            if (user == null && request.EmailOrUsername.Contains('@'))
                user = await _userManager.FindByEmailAsync(request.EmailOrUsername);

            if (user == null)
            {
                _logger.LogWarning(
                    "Reset password failed. User not found. EmailOrUsername: {EmailOrUsername}",
                    request.EmailOrUsername);

                return IdentityResult.Failed(new IdentityError { Description = AppStrings.Errors.UserNotFound });
            }

            var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

            if (result.Succeeded)
            {
                _logger.LogInformation(
                    "Reset password succeeded. UserId: {UserId}, Email: {Email}",
                    user.Id,
                    user.Email);

                if (!user.EmailConfirmed)
                {
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                }

                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);

                return result;
            }

            var errors = string.Join("; ", result.Errors.Select(error => error.Description));

            _logger.LogWarning(
                "Reset password failed. UserId: {UserId}, Email: {Email}, Errors: {Errors}",
                user.Id,
                user.Email,
                errors);

            return result;
        }
    }
}