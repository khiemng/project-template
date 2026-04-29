using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Queries.GetUserById
{
    public class GetUserByIdQuery : IRequest<Result<GetUserByIdResponse>>
    {
        public required Guid UserId { get; set; }
    }
}
