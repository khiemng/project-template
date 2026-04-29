namespace IdentityAdmin.Domain.Users
{
    public class RbacPermission : BaseEntity
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

        public Guid RbacApplicationId { get; set; }
        public required RbacApplication RbacApplication { get; set; }

        public ICollection<RbacRolePermission> RolePermissions { get; set; } = [];
    }
}
