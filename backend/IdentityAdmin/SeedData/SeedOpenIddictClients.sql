SET NOCOUNT ON;
SET NOCOUNT ON;

DECLARE @ApiScope nvarchar(200) = N'user-management-api';

DECLARE @MfHostClientId nvarchar(200) = N'mf-host';
DECLARE @MfHostDisplayName nvarchar(200) = N'Micro FrontEnd Host';
DECLARE @MfHostClientSecret nvarchar(4000) = NULL;
DECLARE @MfHostClientType nvarchar(50) = N'public';
DECLARE @MfHostConsentType nvarchar(50) = N'explicit';
DECLARE @MfHostRedirectUris nvarchar(max) = N'["http://localhost:4200/auth/callback"]';
DECLARE @MfHostPostLogoutRedirectUris nvarchar(max) = N'["http://localhost:4200/logout-information"]';
DECLARE @MfHostPermissions nvarchar(max) = N'[
  "ept:authorization",
  "ept:token",
  "gt:authorization_code",
  "gt:refresh_token",
  "rst:code",
  "scp:profile",
  "scp:email",
  "scp:roles",
  "openid",
  "offline_access"
]';
DECLARE @MfHostRequirements nvarchar(max) = N'["ft:pkce"]';

BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE [OpenIddictApplications]
    SET [DisplayName] = @MfHostDisplayName,
        [ClientSecret] = @MfHostClientSecret,
        [ClientType] = @MfHostClientType,
        [ConsentType] = @MfHostConsentType,
        [Permissions] = @MfHostPermissions,
        [RedirectUris] = @MfHostRedirectUris,
        [PostLogoutRedirectUris] = @MfHostPostLogoutRedirectUris,
        [Requirements] = @MfHostRequirements
    WHERE [ClientId] = @MfHostClientId;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO [OpenIddictApplications]
        (
            [Id],
            [ApplicationType],
            [ClientId],
            [ClientSecret],
            [ClientType],
            [ConcurrencyToken],
            [ConsentType],
            [DisplayName],
            [DisplayNames],
            [JsonWebKeySet],
            [Permissions],
            [PostLogoutRedirectUris],
            [Properties],
            [RedirectUris],
            [Requirements],
            [Settings]
        )
        VALUES
        (
            CONVERT(nvarchar(36), NEWID()),
            NULL,
            @MfHostClientId,
            @MfHostClientSecret,
            @MfHostClientType,
            CONVERT(nvarchar(36), NEWID()),
            @MfHostConsentType,
            @MfHostDisplayName,
            NULL,
            NULL,
            @MfHostPermissions,
            @MfHostPostLogoutRedirectUris,
            NULL,
            @MfHostRedirectUris,
            @MfHostRequirements,
            NULL
        );
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
