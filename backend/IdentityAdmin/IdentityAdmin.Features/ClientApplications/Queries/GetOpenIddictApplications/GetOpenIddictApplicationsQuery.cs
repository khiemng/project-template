using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplications
{
    public class GetOpenIddictApplicationsQuery : IRequest<Result<OpenIddictApplicationPageDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}