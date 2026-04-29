using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Queries.GetRoleAssignmentTree
{
    public class GetRoleAssignmentTreeQuery : IRequest<Result<List<GetRoleAssignmentTreeResponse>>>{}
}
