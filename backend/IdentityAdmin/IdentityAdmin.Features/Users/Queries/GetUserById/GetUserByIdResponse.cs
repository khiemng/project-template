namespace IdentityAdmin.Features.Users.Queries.GetUserById
{
    public record GetUserByIdResponse(
        Guid UserId,
        string UserName,
        string Email,
        string FirstName,
        string LastName,
        string AvatarUrl,
        string FullName,
        string AuthenticationType,
        List<string> Permissions
    );
}
