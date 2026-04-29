namespace IdentityAdmin.Domain.Users
{
    public class RbacGroup : BaseEntity
    {
        public required string Name { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public ICollection<RbacApplication> RbacApplications { get; set; } = [];
    }
}
