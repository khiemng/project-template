using FluentValidation;

namespace IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplicationById
{
    public class GetOpenIddictApplicationByIdValidator : AbstractValidator<GetOpenIddictApplicationByIdQuery>
    {
        public GetOpenIddictApplicationByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Application id is required.");
        }
    }
}