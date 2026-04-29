using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Commands.ResetPasswordViaEmail
{
    public class ResetPasswordViaEmailCommand : IRequest<Result<bool>>
    {
        public required string EmailOrUsername { get; set; }
        public required string ResetUrlBase { get; set; }
    }
}
