using FluentValidation;

namespace IdentityAdmin.Features.Users.Commands.UpdateUserAvatar
{
    public class UpdateUserAvatarValidator : AbstractValidator<UpdateUserAvatarCommand>
    {
        public UpdateUserAvatarValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");
        }
    }
}
