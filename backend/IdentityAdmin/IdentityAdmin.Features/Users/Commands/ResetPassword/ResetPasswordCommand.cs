using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.ResetPassword
{
    public class ResetPasswordCommand : IRequest<IdentityResult>
    {
        public required string EmailOrUsername { get; set; }
        public required string Token { get; set; }
        public required string NewPassword { get; set; }
    }
}
