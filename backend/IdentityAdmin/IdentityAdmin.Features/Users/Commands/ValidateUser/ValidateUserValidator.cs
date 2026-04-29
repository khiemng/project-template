using FluentValidation;

namespace IdentityAdmin.Features.Users.Commands.ValidateUser
{

    public class ValidateUserValidator : AbstractValidator<ValidateUserCommand>
    {
        public ValidateUserValidator()
        {
            RuleFor(x => x.UsernameOrEmail)
                .NotEmpty().WithMessage("User name or email are required.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
