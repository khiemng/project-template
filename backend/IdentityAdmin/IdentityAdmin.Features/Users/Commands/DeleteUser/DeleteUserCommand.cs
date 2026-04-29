using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<Result>
    {
        public required string Id { get; set; }
    }
}
