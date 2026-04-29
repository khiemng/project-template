using IdentityAdmin.SharedKernel.Features;
using MediatR;

namespace IdentityAdmin.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<Result<string>>
    {
        public required Guid Id { get; set; }
        public required string Email { get; set; }
        public List<string> Roles { get; set; } = [];
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public List<Guid>? RoleIds { get; set; }
    }
}
