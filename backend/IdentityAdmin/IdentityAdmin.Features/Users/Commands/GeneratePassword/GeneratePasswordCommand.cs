using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Commands.GeneratePassword
{
    public class GeneratePasswordCommand : IRequest<Result<string>>
    {
        public required string EmailOrUsername { get; set; }
    }
}
