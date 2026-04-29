using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Applications.Queries.GetApplicationPermissions
{
    public class GetAccessPermissionsByApplicationIdQuery : IRequest<Result<List<GetAccessPermissionsByApplicationIdResponse>>>
    {
        public required Guid ApplicationId { get; set; }
    }
}
