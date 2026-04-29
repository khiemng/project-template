using IdentityAdmin.Domain.Users;

namespace IdentityAdmin.Features.Users.Commands.ValidateUser
{
    public class ApplicationUserDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvatarUrl { get; set; }
        public required string AuthenticationType { get; set; }

        //public ICollection<AccessUserPermission> ApplicationUserPermissions { get; set; } = [];
    }
}
