using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.UpdateUserAvatar
{
    public class UpdateUserAvatarCommand : IRequest<IdentityResult>
    {
        public required string Id { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
