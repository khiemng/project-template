using OpenIddict.Abstractions;

namespace IdentityAdmin.Features.ClientApplications.Support
{
    internal static class OpenIddictApplicationConstants
    {
        public const string ConfidentialClientType = "confidential";
        public const string PublicClientType = "public";
        public const string ExplicitConsentType = "explicit";
        public static readonly string[] AllowedClientTypes = [ConfidentialClientType, PublicClientType];
        public static readonly string[] AllowedConsentTypes = [
            ExplicitConsentType,
            "implicit",
            "external",
            "systematic"
        ];
        public const int MaxPageSize = 100;
        public static readonly string ProofKeyRequirement = OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange;
    }
}