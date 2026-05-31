using FluentValidation;
using IdentityAdmin.Features.ClientApplications.Support;

namespace IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication
{
    public class CreateOpenIddictApplicationValidator : AbstractValidator<CreateOpenIddictApplicationCommand>
    {
        public CreateOpenIddictApplicationValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty().WithMessage("Client id is required.")
                .MaximumLength(200);

            RuleFor(x => x.DisplayName)
                .NotEmpty().WithMessage("Display name is required.")
                .MaximumLength(200);

            RuleFor(x => x.ClientType)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Client type is required.")
                .Must(value => OpenIddictApplicationConstants.AllowedClientTypes.Contains(value, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Client type must be either 'confidential' or 'public'.");

            RuleFor(x => x.ConsentType)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Consent type is required.")
                .Must(value => OpenIddictApplicationConstants.AllowedConsentTypes.Contains(value, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Consent type is not supported.");

            RuleForEach(x => x.RedirectUris)
                .Must(OpenIddictRedirectUriValidator.IsValid)
                .WithMessage("Redirect URIs must be absolute HTTPS URIs, except localhost HTTP URIs.");

            RuleForEach(x => x.PostLogoutRedirectUris)
                .Must(OpenIddictRedirectUriValidator.IsValid)
                .WithMessage("Post logout redirect URIs must be absolute HTTPS URIs, except localhost HTTP URIs.");

            RuleFor(x => x.ClientSecret)
                .Empty()
                .When(x => x.ClientType.Equals(OpenIddictApplicationConstants.PublicClientType, StringComparison.OrdinalIgnoreCase))
                .WithMessage("Public clients cannot define a client secret.");

            RuleFor(x => x.Permissions)
                .Must(permissions => permissions.Count > 0)
                .WithMessage("At least one permission is required.");
        }
    }
}