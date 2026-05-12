using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication
{
    public class CreateOpenIddictApplicationCommand : IRequest<Result<CreatedOpenIddictApplicationDto>>
    {
        public required string ClientId { get; set; }
        public required string DisplayName { get; set; }
        public required string ClientType { get; set; }
        public string ConsentType { get; set; } = "explicit";
        public List<string> RedirectUris { get; set; } = [];
        public List<string> PostLogoutRedirectUris { get; set; } = [];
        public List<string> Permissions { get; set; } = [];
        public bool RequirePkce { get; set; }
        public string? ClientSecret { get; set; }
    }
}