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

            RuleFor(x => x.ResetUrlBase)
                .NotEmpty().WithMessage("Reset URL base is required.")
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .WithMessage("Reset URL base must be a valid absolute URL.");
        }
    }
}
