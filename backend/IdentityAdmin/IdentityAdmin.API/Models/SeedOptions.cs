namespace IdentityAdmin.API.Models
{
    public sealed class SeedOptions
    {
        public DefaultAdminOptions DefaultAdmin { get; set; } = new();
    }

    public sealed class DefaultAdminOptions
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AuthenticationType { get; set; } = "Local";
        public string Password { get; set; } = string.Empty;
        public string[] Roles { get; set; } = [];
    }
}