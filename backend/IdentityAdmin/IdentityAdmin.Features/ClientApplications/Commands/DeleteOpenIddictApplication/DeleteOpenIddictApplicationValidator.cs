using FluentValidation;

namespace IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication
{
    public class DeleteOpenIddictApplicationValidator : AbstractValidator<DeleteOpenIddictApplicationCommand>
    {
        public DeleteOpenIddictApplicationValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Application id is required.");
        }
    }
}