using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.ActivateAccount
{
    public class ActivatedAccountCommand: IRequest<IdentityResult>
    {
        public required string UserId { get; set; }
        public required string Token { get; set; }
    }
}
