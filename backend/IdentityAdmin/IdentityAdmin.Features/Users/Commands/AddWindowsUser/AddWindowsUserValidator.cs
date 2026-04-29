using FluentValidation;

namespace IdentityAdmin.Features.Users.Commands.AddWindowsUser
{
    public class AddWindowsUserValidator : AbstractValidator<AddWindowsUserCommand>
    {
        public AddWindowsUserValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User name is required.")
                .MaximumLength(256).WithMessage("User name must not exceed 256 characters.");
        }
    }
}
