namespace IdentityAdmin.Features.Users.Queries.GetUserProfile
{
    public record GetUserProfileResponse(
        string Id,
        string Username,
        string Email,
        string? FirstName,
        string? LastName,
        string? AvatarUrl);
}
