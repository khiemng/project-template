using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Queries.GetRoles
{
    public class GetRolesQuery : IRequest<Result<List<GetRolesResponse>>>
    {
    }
}
