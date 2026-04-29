using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.ResetPasswordViaEmail
{
    public class ResetPasswordViaEmailHandler : IRequestHandler<ResetPasswordViaEmailCommand, Result<bool>>
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        public ResetPasswordViaEmailHandler(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<Result<bool>> Handle(ResetPasswordViaEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.EmailOrUsername);
            if (user == null && request.EmailOrUsername.Contains('@'))
                user = await _userManager.FindByEmailAsync(request.EmailOrUsername);

            if (user == null || string.IsNullOrEmpty(user.Email))
                return Result<bool>.Fail(AppStrings.Errors.ResetPasswordFailure);

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var resetUrl = $"{request.ResetUrlBase}?email={Uri.EscapeDataString(user.Email)}&token={encodedToken}";

            var subject = EmailTemplates.Subjects.PasswordReset;
            var body = string.Format(EmailTemplates.Bodies.PasswordResetHtml, resetUrl);

            await _emailService.SendEmailAsync(user.Email, subject, body);
            return Result<bool>.Ok(true); ;
        }
    }
}
