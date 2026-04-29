namespace IdentityAdmin.Web.Dtos
{
    public class GetUserByIdDto
    {
        public required Guid Id { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? FullName { get; set; }
        public string? AuthenticationType { get; set; }
        public List<string>? GroupCodes { get; set; }
        public List<string>? ApplicationCodes { get; set; }
        public List<string>? PermissionCodes { get; set; }
    }
}
