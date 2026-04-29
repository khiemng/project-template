using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Queries.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<Result<List<GetAllUsersResponse>>>
    {
    }
}
