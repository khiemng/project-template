namespace IdentityAdmin.Features.Applications.Queries.GetApplicationRolesByApplicationId
{
    public record GetAccessApplicationsByGroupIdResponse(Guid Id, string Code, string Name, Guid ApplicationId);
}
