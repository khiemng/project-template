namespace IdentityAdmin.Features.Users.Queries.GetAllUsers
{
    public record GetAllUsersResponse(
        string Id,
        string UserName,
        string Email,
        string? FirstName,
        string? LastName,
        string? AvatarUrl,
        string? AuthenticationType,
        bool EmailConfirmed
    );
}
