using Microsoft.AspNetCore.Identity;

namespace IdentityAdmin.Domain.Users
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public string? Description { get; set; }

        public virtual ICollection<RbacRolePermission> RbacRolePermissions { get; set; } = [];
    }
}
