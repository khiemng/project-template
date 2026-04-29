using FluentValidation;

namespace IdentityAdmin.Features.Users.Commands.ActivateAccount
{

    public class ActivatedAccountValidator : AbstractValidator<ActivatedAccountCommand>
    {
        public ActivatedAccountValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");

            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Token is required.");
        }
    }
}
