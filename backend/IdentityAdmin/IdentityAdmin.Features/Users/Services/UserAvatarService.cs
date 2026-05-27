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

            // Validate actual file content via magic bytes — do not trust Content-Type header alone
            using var headerStream = file.OpenReadStream();
            var header = new byte[12];
            var bytesRead = await headerStream.ReadAsync(header, 0, header.Length);
            if (!IsAllowedImageMagicBytes(header, bytesRead))
                return (false, string.Empty, "File content does not match an allowed image type.");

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

        private static bool IsAllowedImageMagicBytes(byte[] header, int length)
        {
            if (length < 4) return false;

            // JPEG: FF D8 FF
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                return true;

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (length >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
                return true;

            // GIF: 47 49 46 38 (GIF8)
            if (header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38)
                return true;

            // WebP: 52 49 46 46 ?? ?? ?? ?? 57 45 42 50
            if (length >= 12 &&
                header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
                return true;

            return false;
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