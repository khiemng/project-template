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

        public static OpenIddictEntityFrameworkCoreApplication CreateApplication(
            string clientId,
            string displayName,
            string clientType,
            string consentType,
            IEnumerable<string> redirectUris,
            IEnumerable<string> postLogoutRedirectUris,
            IEnumerable<string> permissions,
            bool requirePkce,
            string? clientSecret)
        {
            var application = new OpenIddictEntityFrameworkCoreApplication
            {
                Id = Guid.NewGuid().ToString(),
                ConcurrencyToken = Guid.NewGuid().ToString()
            };

            ApplyManagedFields(
                application,
                clientId,
                displayName,
                clientType,
                consentType,
                redirectUris,
                postLogoutRedirectUris,
                permissions,
                requirePkce,
                clientSecret,
                overwriteClientSecret: true);

            return application;
        }

        public static void ApplyManagedFields(
            OpenIddictEntityFrameworkCoreApplication application,
            string clientId,
            string displayName,
            string clientType,
            string consentType,
            IEnumerable<string> redirectUris,
            IEnumerable<string> postLogoutRedirectUris,
            IEnumerable<string> permissions,
            bool requirePkce,
            string? clientSecret = null,
            bool overwriteClientSecret = false)
        {
            application.ClientId = clientId.Trim();
            application.DisplayName = displayName.Trim();
            application.ClientType = clientType.Trim().ToLowerInvariant();
            application.ConsentType = consentType.Trim().ToLowerInvariant();
            application.RedirectUris = SerializeStringList(redirectUris);
            application.PostLogoutRedirectUris = SerializeStringList(postLogoutRedirectUris);
            application.Permissions = SerializeStringList(permissions);
            application.Requirements = BuildRequirements(application.Requirements, requirePkce);
            application.ConcurrencyToken ??= Guid.NewGuid().ToString();

            if (overwriteClientSecret)
            {
                application.ClientSecret = string.IsNullOrWhiteSpace(clientSecret)
                    ? null
                    : clientSecret.Trim();
            }
        }

        private static string? BuildRequirements(string? existingRequirements, bool requirePkce)
        {
            var requirements = ParseStringList(existingRequirements)
                .Where(requirement => !requirement.Equals(OpenIddictApplicationConstants.ProofKeyRequirement, StringComparison.Ordinal))
                .ToList();

            if (requirePkce)
            {
                requirements.Add(OpenIddictApplicationConstants.ProofKeyRequirement);
            }

            return SerializeStringList(requirements);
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