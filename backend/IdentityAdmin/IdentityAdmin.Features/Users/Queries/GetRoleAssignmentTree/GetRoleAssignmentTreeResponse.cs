namespace IdentityAdmin.Features.Users.Queries.GetRoleAssignmentTree
{
    public record GetRoleAssignmentTreeResponse(
        string Id,
        string Name,
        List<GetRoleAssignmentTreeResponse>? Children,
        string? description);
}
