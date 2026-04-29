using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Commands.ValidateUser
{
    public class ValidateUserCommand : IRequest<Result<Guid>>
    {
        public required string UsernameOrEmail { get; set; }
        public required string Password { get; set; }
    }
}
