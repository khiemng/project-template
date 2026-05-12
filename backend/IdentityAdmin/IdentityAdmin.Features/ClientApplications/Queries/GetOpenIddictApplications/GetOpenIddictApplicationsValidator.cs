using FluentValidation;
using IdentityAdmin.Features.ClientApplications.Support;

namespace IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplications
{
    public class GetOpenIddictApplicationsValidator : AbstractValidator<GetOpenIddictApplicationsQuery>
    {
        public GetOpenIddictApplicationsValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Page must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, OpenIddictApplicationConstants.MaxPageSize)
                .WithMessage($"Page size must be between 1 and {OpenIddictApplicationConstants.MaxPageSize}.");
        }
    }
}