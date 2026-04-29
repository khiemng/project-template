namespace IdentityAdmin.Domain.Users
{
    public class RbacApplication : BaseEntity
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

        public Guid RbacGroupId { get; set; }
        public required RbacGroup RbacGroup { get; set; }

        public ICollection<RbacPermission> RbacPermissions { get; set; } = [];
    }
}
