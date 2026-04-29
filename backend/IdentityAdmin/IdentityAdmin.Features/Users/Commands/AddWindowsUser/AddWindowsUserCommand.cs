using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Commands.AddWindowsUser
{
    public class AddWindowsUserCommand : IRequest<Result<string>>
    {
        public required string UserName { get; set; }
    }
}
