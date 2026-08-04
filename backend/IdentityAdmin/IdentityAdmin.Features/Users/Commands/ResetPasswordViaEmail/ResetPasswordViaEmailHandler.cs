using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.Infrastructure.Services.Outbox;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IdentityAdmin.Features.Users.Commands.ResetPasswordViaEmail
{
    public class ResetPasswordViaEmailHandler : IRequestHandler<ResetPasswordViaEmailCommand, Result<bool>>
    {
        private const string ResetPasswordUrlConfigKey = "Frontends:ShellAppResetPassword";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IIdentityAdminDbContext _dbContext;
        private readonly IEmailOutboxService _emailOutboxService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ResetPasswordViaEmailHandler> _logger;

        public ResetPasswordViaEmailHandler(
            UserManager<ApplicationUser> userManager,
            IIdentityAdminDbContext dbContext,
            IEmailOutboxService emailOutboxService,
            IConfiguration configuration,
            ILogger<ResetPasswordViaEmailHandler> logger)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _emailOutboxService = emailOutboxService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<Result<bool>> Handle(ResetPasswordViaEmailCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Password reset email generation started. EmailOrUsername: {EmailOrUsername}",
                request.EmailOrUsername);

            var user = await _userManager.FindByEmailAsync(request.EmailOrUsername);
            if (user == null && request.EmailOrUsername.Contains('@'))
                user = await _userManager.FindByNameAsync(request.EmailOrUsername);

            if (user == null || string.IsNullOrEmpty(user.Email))
            {
                _logger.LogWarning(
                    "Password reset email generation failed. User not found or email missing. EmailOrUsername: {EmailOrUsername}",
                    request.EmailOrUsername);

                return Result<bool>.Fail(AppStrings.Errors.ResetPasswordFailure);
            }

            var resetUrlBase = _configuration[ResetPasswordUrlConfigKey];
            if (string.IsNullOrWhiteSpace(resetUrlBase))
            {
                _logger.LogWarning(
                    "Password reset email generation failed. Reset URL base is missing. UserId: {UserId}, Email: {Email}",
                    user.Id,
                    user.Email);

                return Result<bool>.Fail("Password reset is not configured.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var resetUrl = $"{resetUrlBase.TrimEnd('/')}?email={Uri.EscapeDataString(user.Email)}&token={encodedToken}";

            _logger.LogInformation(
                "Password reset token generated. UserId: {UserId}, Email: {Email}, TokenLength: {TokenLength}",
                user.Id,
                user.Email,
                token.Length);

            var subject = EmailTemplates.Subjects.PasswordReset;
            var body = string.Format(EmailTemplates.Bodies.PasswordResetHtml, resetUrl);

            await _emailOutboxService.EnqueueAsync(user.Email, subject, body, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Password reset email queued. UserId: {UserId}, Email: {Email}",
                user.Id,
                user.Email);

            return Result<bool>.Ok(true); ;
        }
    }
}
