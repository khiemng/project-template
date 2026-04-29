using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Applications.Queries.GetApplications
{
    public class GetAccessGroupsQuery : IRequest<Result<List<GetAccessGroupsResponse>>>
    {
    }
}
