using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Queries.GetUserProfile
{
    public class GetUserProfileQuery : IRequest<Result<GetUserProfileResponse>>
    {
        public required string Id { get; set; }
    }
}
