using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Applications.Queries.GetApplicationRolesByApplicationId
{
    public class GetAccessApplicationsByGroupIdQuery : IRequest<Result<List<GetAccessApplicationsByGroupIdResponse>>>
    {
        public required Guid GroupId { get; set; }
    }
}
