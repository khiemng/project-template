using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplicationById
{
    public class GetOpenIddictApplicationByIdQuery : IRequest<Result<OpenIddictApplicationDetailDto>>
    {
        public required string Id { get; set; }
    }
}