using IdentityAdmin.Features.Users.Constants;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Features.Users.Commands.AddUser
{
    public class AddUserCommand : IRequest<Result<string>>
    {
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public required string AuthenticationType { get; set; } = AuthenticationTypeConst.Local;
        public List<string>? RoleIds { get; set; } = [];
    }
}
