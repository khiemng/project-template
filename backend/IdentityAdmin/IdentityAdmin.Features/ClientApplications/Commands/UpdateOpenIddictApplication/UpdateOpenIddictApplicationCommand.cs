using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.ClientApplications.Commands.UpdateOpenIddictApplication
{
    public class UpdateOpenIddictApplicationCommand : IRequest<Result>
    {
        public string Id { get; set; } = string.Empty;
        public required string ClientId { get; set; }
        public required string DisplayName { get; set; }
        public string ConsentType { get; set; } = "explicit";
        public List<string> RedirectUris { get; set; } = [];
        public List<string> PostLogoutRedirectUris { get; set; } = [];
        public List<string> Permissions { get; set; } = [];
        public bool RequirePkce { get; set; }
    }
}