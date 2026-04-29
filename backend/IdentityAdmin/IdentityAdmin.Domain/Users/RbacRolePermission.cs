namespace IdentityAdmin.Domain.Users
{
    public class RbacRolePermission
    {
        public Guid ApplicationRoleId { get; set; }
        public ApplicationRole? ApplicationRole { get; set; }

        public Guid RbacPermissionId { get; set; }
        public RbacPermission? RbacPermission { get; set; }
    }
}
