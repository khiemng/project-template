namespace IdentityAdmin.Features.ClientApplications.Contracts
{
    public sealed record OpenIddictApplicationListItemDto(
        string Id,
        string ClientId,
        string DisplayName,
        string ClientType,
        string ConsentType,
        bool HasClientSecret,
        int RedirectUriCount,
        bool RequirePkce);

    public sealed record OpenIddictApplicationDetailDto(
        string Id,
        string ClientId,
        string DisplayName,
        string ClientType,
        string ConsentType,
        IReadOnlyList<string> RedirectUris,
        IReadOnlyList<string> PostLogoutRedirectUris,
        IReadOnlyList<string> Permissions,
        bool HasClientSecret,
        bool RequirePkce);

    public sealed record OpenIddictApplicationPageDto(
        IReadOnlyList<OpenIddictApplicationListItemDto> Items,
        int Page,
        int PageSize,
        int TotalCount);

    public sealed record CreatedOpenIddictApplicationDto(
        string Id,
        string ClientId,
        string? ClientSecret);
}