namespace IdentityAdmin.Features.ClientApplications.Support
{
    internal static class OpenIddictRedirectUriValidator
    {
        public static bool IsValid(string? uri)
        {
            if (string.IsNullOrWhiteSpace(uri))
            {
                return false;
            }

            if (!Uri.TryCreate(uri, UriKind.Absolute, out var parsedUri))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(parsedUri.Fragment))
            {
                return false;
            }

            if (parsedUri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return parsedUri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
                && parsedUri.IsLoopback;
        }
    }
}