using FluentValidation;

namespace IdentityAdmin.Features.Users.Commands.ResetPasswordViaEmail
{
    public class ResetPasswordViaEmailValidator : AbstractValidator<ResetPasswordViaEmailCommand>
    {
        public ResetPasswordViaEmailValidator()
        {
            RuleFor(x => x.EmailOrUsername)
                .NotEmpty().WithMessage("Email or username is required.")
                .MaximumLength(256).WithMessage("Email or username must not exceed 256 characters.");
        }
    }
}
