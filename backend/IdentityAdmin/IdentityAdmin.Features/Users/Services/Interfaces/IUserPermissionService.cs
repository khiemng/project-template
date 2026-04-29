namespace IdentityAdmin.Features.Users.Services.Interfaces
{
    public interface IUserPermissionService
    {
        Task<List<string>> GetUserPermissionsAsync(Guid userId);
    }
}
