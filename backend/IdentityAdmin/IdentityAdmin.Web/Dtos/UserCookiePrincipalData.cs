namespace IdentityAdmin.Web.Dtos
{
    public class UserCookiePrincipalData
    {
        public required Guid UserId { get; set; }
        public required List<string> Permissions { get; set; }
    }
}
