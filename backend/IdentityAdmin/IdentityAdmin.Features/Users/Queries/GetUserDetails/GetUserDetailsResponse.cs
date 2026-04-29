namespace IdentityAdmin.Features.Users.Queries.GetUserDetails
{
    public record GetUserDetailsResponse(
        Guid Id,
        string UserName,
        string Email,
        string FirstName,
        string LastName,
        List<Guid> RoleIds
    );
}
