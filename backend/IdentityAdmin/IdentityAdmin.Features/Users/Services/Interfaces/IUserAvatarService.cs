using Microsoft.AspNetCore.Http;

namespace IdentityAdmin.Features.Users.Services.Interfaces
{
    public interface IUserAvatarService
    {
        Task<(bool Success, string FileName, string Error)> UploadAvatarAsync(string userId, IFormFile file);
        void DeleteAvatar(string fileName);
        (Stream? FileStream, string ContentType)? GetAvatarFile(string fileName);
    }
}