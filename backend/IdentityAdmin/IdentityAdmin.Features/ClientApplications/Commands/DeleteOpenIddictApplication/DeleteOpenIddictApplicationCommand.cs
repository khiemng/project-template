using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication
{
    public class DeleteOpenIddictApplicationCommand : IRequest<Result>
    {
        public required string Id { get; set; }
    }
}