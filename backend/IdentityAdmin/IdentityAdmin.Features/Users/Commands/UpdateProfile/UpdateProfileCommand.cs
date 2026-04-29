using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Commands.UpdateProfile
{
    public class UpdateProfileCommand : IRequest<Result<string>>
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
