using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Queries.GetUserDetails
{
    public class GetUserDetailsQuery : IRequest<Result<GetUserDetailsResponse>>
    {
        public required Guid UserId { get; set; }
    }
}
