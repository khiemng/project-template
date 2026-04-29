using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.EntityFrameworkCore;
using OpenIddict.EntityFrameworkCore.Models;
using System.Text.Json;

namespace IdentityAdmin.Web.Services
{
    public interface IPostLogoutRedirectUriService
    {
        Task<string> GetValidRedirectUriAsync(string clientId);
    }

    public class PostLogoutRedirectUriService : IPostLogoutRedirectUriService
    {
        private readonly IIdentityAdminDbContext _dbContext;

        public PostLogoutRedirectUriService(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<string> GetValidRedirectUriAsync(string clientId)
        {
            if (string.IsNullOrEmpty(clientId))
                return "/";

            var client = await _dbContext.Set<OpenIddictEntityFrameworkCoreApplication>()
                                         .FirstOrDefaultAsync(c => c.ClientId == clientId);

            if (client == null || string.IsNullOrEmpty(client.PostLogoutRedirectUris))
                return "/";

            string[] uris;
            try
            {
                uris = JsonSerializer.Deserialize<string[]>(client.PostLogoutRedirectUris) ?? Array.Empty<string>();
            }
            catch
            {
                return "/";
            }

            return uris.FirstOrDefault(u => !string.IsNullOrEmpty(u)) ?? "/";
        }
    }
}
