using IdentityAdmin.Features.Users.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;

namespace IdentityAdmin.Features.Users.Services
{
    public class UserAvatarService : IUserAvatarService
    {
        private readonly IWebHostEnvironment _env;

        public UserAvatarService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<(bool Success, string FileName, string Error)> UploadAvatarAsync(string userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return (false, string.Empty, "File is empty.");

            var allowed = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowed.Contains(file.ContentType))
                return (false, string.Empty, "Unsupported image type.");

            const long maxBytes = 2 * 1024 * 1024;
            if (file.Length > maxBytes)
                return (false, string.Empty, "File too large (max 2 MB).");

            var ext = Path.GetExtension(file.FileName);
            var safeExt = string.IsNullOrWhiteSpace(ext) ? ".img" : ext.ToLowerInvariant();
            var fileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmssfff}{safeExt}";

            var avatarsDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads/avatars");
            if (!Directory.Exists(avatarsDir))
                Directory.CreateDirectory(avatarsDir);

            var filePath = Path.Combine(avatarsDir, fileName);
            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return (true, fileName, string.Empty);
        }

        public void DeleteAvatar(string fileName)
        {
            var avatarsDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads/avatars");
            var filePath = Path.Combine(avatarsDir, fileName);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        public (Stream? FileStream, string ContentType)? GetAvatarFile(string fileName)
        {
            var avatarsDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads/avatars");
            var filePath = Path.Combine(avatarsDir, fileName);

            if (!System.IO.File.Exists(filePath))
                return null;

            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(filePath, out var contentType))
                contentType = "application/octet-stream";

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }
    }
}