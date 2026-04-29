using IdentityAdmin.Features.Users.Constants;

namespace IdentityAdmin.API.Data.Requests
{
    public class AddUserRequest
    {
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string AuthenticationType { get; set; } = AuthenticationTypeConst.Local;
        public List<string>? RoleIds { get; set; } = [];
    }
}