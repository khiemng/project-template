using System.Text.Json;
using OpenIddict.EntityFrameworkCore.Models;
using IdentityAdmin.Features.ClientApplications.Contracts;

namespace IdentityAdmin.Features.ClientApplications.Support
{
    internal static class OpenIddictApplicationSerialization
    {
        public static IReadOnlyList<string> ParseStringList(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return [];
            }

            try
            {
                return JsonSerializer.Deserialize<List<string>>(value) ?? [];
            }
            catch (JsonException)
            {
                return [];
            }
        }

        public static string? SerializeStringList(IEnumerable<string> values)
        {
            var normalized = values
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            return normalized.Length == 0 ? null : JsonSerializer.Serialize(normalized);
        }

        public static OpenIddictApplicationListItemDto ToListItem(OpenIddictEntityFrameworkCoreApplication application)
        {
            var redirectUris = ParseStringList(application.RedirectUris);
            var requirements = ParseStringList(application.Requirements);

            return new OpenIddictApplicationListItemDto(
                application.Id ?? string.Empty,
                application.ClientId ?? string.Empty,
                application.DisplayName ?? string.Empty,
                application.ClientType ?? OpenIddictApplicationConstants.ConfidentialClientType,
                application.ConsentType ?? OpenIddictApplicationConstants.ExplicitConsentType,
                !string.IsNullOrWhiteSpace(application.ClientSecret),
                redirectUris.Count,
                requirements.Contains(OpenIddictApplicationConstants.ProofKeyRequirement, StringComparer.Ordinal));
        }

        public static OpenIddictApplicationDetailDto ToDetail(OpenIddictEntityFrameworkCoreApplication application)
        {
            var redirectUris = ParseStringList(application.RedirectUris);
            var postLogoutRedirectUris = ParseStringList(application.PostLogoutRedirectUris);
            var permissions = ParseStringList(application.Permissions);
            var requirements = ParseStringList(application.Requirements);

            return new OpenIddictApplicationDetailDto(
                application.Id ?? string.Empty,
                application.ClientId ?? string.Empty,
                application.DisplayName ?? string.Empty,
                application.ClientType ?? OpenIddictApplicationConstants.ConfidentialClientType,
                application.ConsentType ?? OpenIddictApplicationConstants.ExplicitConsentType,
                redirectUris,
                postLogoutRedirectUris,
                permissions,
                !string.IsNullOrWhiteSpace(application.ClientSecret),
                requirements.Contains(OpenIddictApplicationConstants.ProofKeyRequirement, StringComparer.Ordinal));
        }
    }
}