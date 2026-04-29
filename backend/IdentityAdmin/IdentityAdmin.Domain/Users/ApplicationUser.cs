using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Domain.Users
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvatarUrl { get; set; }
        public required string AuthenticationType { get; set; }
    }
}
