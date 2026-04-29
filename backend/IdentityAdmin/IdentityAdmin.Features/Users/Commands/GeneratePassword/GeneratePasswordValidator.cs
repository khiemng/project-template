using FluentValidation;

namespace IdentityAdmin.Features.Users.Commands.GeneratePassword
{
    public class GeneratePasswordValidator : AbstractValidator<GeneratePasswordCommand>
    {
        public GeneratePasswordValidator()
        {
            RuleFor(x => x.EmailOrUsername)
                .NotEmpty().WithMessage("Email or Username is required");
        }
    }
}
