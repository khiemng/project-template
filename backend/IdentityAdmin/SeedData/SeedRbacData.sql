SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @SystemGroupSeedId uniqueidentifier = '11111111-1111-1111-1111-111111111101';
    DECLARE @UserManagementApplicationSeedId uniqueidentifier = '11111111-1111-1111-1111-111111111102';
    DECLARE @ClientAppsManagementApplicationSeedId uniqueidentifier = '11111111-1111-1111-1111-111111111103';

    IF NOT EXISTS (
        SELECT 1
        FROM [RbacGroups]
        WHERE [Code] = N'System')
    BEGIN
        INSERT INTO [RbacGroups] ([Id], [Name], [Code], [Description])
        VALUES (@SystemGroupSeedId, N'System', N'System', N'System Group');
    END;

    DECLARE @SystemGroupId uniqueidentifier = (
        SELECT TOP (1) [Id]
        FROM [RbacGroups]
        WHERE [Code] = N'System'
        ORDER BY CASE WHEN [Id] = @SystemGroupSeedId THEN 0 ELSE 1 END, [Id]);

    DECLARE @ExistingUserManagementApplicationId uniqueidentifier = (
        SELECT TOP (1) [Id]
        FROM [RbacApplication]
        WHERE [Code] = N'UserManagement'
        ORDER BY CASE WHEN [Id] = @UserManagementApplicationSeedId THEN 0 ELSE 1 END, [Id]);

    IF @ExistingUserManagementApplicationId IS NULL
    BEGIN
        INSERT INTO [RbacApplication] ([Id], [Code], [Name], [Description], [RbacGroupId])
        VALUES (@UserManagementApplicationSeedId, N'UserManagement', N'User Management', NULL, @SystemGroupId);
    END
    ELSE
    BEGIN
        UPDATE [RbacApplication]
        SET [Code] = N'UserManagement',
            [Name] = N'User Management',
            [RbacGroupId] = @SystemGroupId
        WHERE [Id] = @ExistingUserManagementApplicationId;
    END;

    DECLARE @ExistingClientAppsManagementApplicationId uniqueidentifier = (
        SELECT TOP (1) [Id]
        FROM [RbacApplication]
        WHERE [Code] = N'ClientAppsManagement'
        ORDER BY CASE WHEN [Id] = @ClientAppsManagementApplicationSeedId THEN 0 ELSE 1 END, [Id]);

    IF @ExistingClientAppsManagementApplicationId IS NULL
    BEGIN
        INSERT INTO [RbacApplication] ([Id], [Code], [Name], [Description], [RbacGroupId])
        VALUES (@ClientAppsManagementApplicationSeedId, N'ClientAppsManagement', N'Client Apps Management', NULL, @SystemGroupId);
    END
    ELSE
    BEGIN
        UPDATE [RbacApplication]
        SET [Code] = N'ClientAppsManagement',
            [Name] = N'Client Apps Management',
            [RbacGroupId] = @SystemGroupId
        WHERE [Id] = @ExistingClientAppsManagementApplicationId;
    END;

    DECLARE @Permissions TABLE
    (
        [SeedId] uniqueidentifier NOT NULL,
        [PermissionCode] nvarchar(50) NOT NULL,
        [PermissionName] nvarchar(256) NOT NULL,
        [PermissionDescription] nvarchar(max) NULL,
        [ApplicationCode] nvarchar(100) NOT NULL,
        [LegacyPermissionName] nvarchar(256) NULL,
        [LegacyApplicationCode] nvarchar(100) NULL
    );

    INSERT INTO @Permissions ([SeedId], [PermissionCode], [PermissionName], [PermissionDescription], [ApplicationCode], [LegacyPermissionName], [LegacyApplicationCode])
    VALUES
        ('11111111-1111-1111-1111-111111111201', N'Read', N'User.Read', N'Read users', N'UserManagement', NULL, NULL),
        ('11111111-1111-1111-1111-111111111202', N'Write', N'User.Write', N'Write users', N'UserManagement', NULL, NULL),
        ('11111111-1111-1111-1111-111111111203', N'Delete', N'User.Delete', N'Delete users', N'UserManagement', NULL, NULL),
        ('11111111-1111-1111-1111-111111111204', N'Read', N'ClientAppsManagement.Read', N'Read client applications', N'ClientAppsManagement', N'System.ApplicationManagement.Read', N'ApplicationManagement'),
        ('11111111-1111-1111-1111-111111111205', N'Write', N'ClientAppsManagement.Write', N'Create or update client applications', N'ClientAppsManagement', N'System.ApplicationManagement.Write', N'ApplicationManagement'),
        ('11111111-1111-1111-1111-111111111206', N'Delete', N'ClientAppsManagement.Delete', N'Delete client applications', N'ClientAppsManagement', N'System.ApplicationManagement.Delete', N'ApplicationManagement');

    DECLARE @PermissionSeedId uniqueidentifier;
    DECLARE @PermissionCode nvarchar(50);
    DECLARE @PermissionName nvarchar(256);
    DECLARE @PermissionDescription nvarchar(max);
    DECLARE @PermissionApplicationCode nvarchar(100);
    DECLARE @LegacyPermissionName nvarchar(256);
    DECLARE @LegacyPermissionApplicationCode nvarchar(100);
    DECLARE @ResolvedPermissionApplicationId uniqueidentifier;
    DECLARE @ResolvedPermissionId uniqueidentifier;

    WHILE EXISTS (SELECT 1 FROM @Permissions)
    BEGIN
        SELECT TOP (1)
            @PermissionSeedId = [SeedId],
            @PermissionCode = [PermissionCode],
            @PermissionName = [PermissionName],
            @PermissionDescription = [PermissionDescription],
            @PermissionApplicationCode = [ApplicationCode],
            @LegacyPermissionName = [LegacyPermissionName],
            @LegacyPermissionApplicationCode = [LegacyApplicationCode]
        FROM @Permissions
        ORDER BY [PermissionName];

        SET @ResolvedPermissionApplicationId = (
            SELECT TOP (1) [Id]
            FROM [RbacApplication]
            WHERE [Code] = @PermissionApplicationCode
            ORDER BY [Id]);

        SET @ResolvedPermissionId = (
            SELECT TOP (1) [p].[Id]
            FROM [RbacPermission] AS [p]
            INNER JOIN [RbacApplication] AS [a]
                ON [a].[Id] = [p].[RbacApplicationId]
            WHERE ([p].[Name] = @PermissionName AND [a].[Code] = @PermissionApplicationCode)
               OR ([p].[Code] = @PermissionCode AND [a].[Code] = @PermissionApplicationCode)
               OR (
                    @LegacyPermissionName IS NOT NULL
                    AND (
                        [p].[Name] = @LegacyPermissionName
                        OR ([p].[Code] = @PermissionCode AND [a].[Code] = @LegacyPermissionApplicationCode)
                    )
               )
            ORDER BY
                CASE
                    WHEN [p].[Name] = @PermissionName AND [a].[Code] = @PermissionApplicationCode THEN 0
                    WHEN [p].[Code] = @PermissionCode AND [a].[Code] = @PermissionApplicationCode THEN 1
                    WHEN @LegacyPermissionName IS NOT NULL AND [p].[Name] = @LegacyPermissionName THEN 2
                    ELSE 3
                END,
                [p].[Id]);

        IF @ResolvedPermissionId IS NULL
        BEGIN
            INSERT INTO [RbacPermission] ([Id], [Code], [Name], [Description], [RbacApplicationId])
            VALUES (@PermissionSeedId, @PermissionCode, @PermissionName, @PermissionDescription, @ResolvedPermissionApplicationId);
        END
        ELSE
        BEGIN
            UPDATE [RbacPermission]
            SET [Code] = @PermissionCode,
                [Name] = @PermissionName,
                [Description] = @PermissionDescription,
                [RbacApplicationId] = @ResolvedPermissionApplicationId
            WHERE [Id] = @ResolvedPermissionId;
        END;

        DELETE FROM @Permissions
        WHERE [SeedId] = @PermissionSeedId;
    END;

    DECLARE @Roles TABLE
    (
        [SeedId] uniqueidentifier NOT NULL,
        [RoleName] nvarchar(256) NOT NULL,
        [RoleDescription] nvarchar(max) NULL,
        [LegacyRoleName] nvarchar(256) NULL
    );

    INSERT INTO @Roles ([SeedId], [RoleName], [RoleDescription], [LegacyRoleName])
    VALUES
        ('11111111-1111-1111-1111-111111111301', N'UserManagement_Admin', N'Full access to user management features', NULL),
        ('11111111-1111-1111-1111-111111111302', N'UserManagement_Editor', N'Can view and edit users', NULL),
        ('11111111-1111-1111-1111-111111111303', N'UserManagement_Viewer', N'Can view users', NULL),
        ('11111111-1111-1111-1111-111111111304', N'ClientAppsManagement_Admin', N'Full access to client application management', N'ClientManagement_Admin'),
        ('11111111-1111-1111-1111-111111111305', N'ClientAppsManagement_Editor', N'Can view and edit client applications', N'ClientManagement_Editor'),
        ('11111111-1111-1111-1111-111111111306', N'ClientAppsManagement_Viewer', N'Can view client applications', N'ClientManagement_Viewer');

    DECLARE @RoleSeedId uniqueidentifier;
    DECLARE @RoleName nvarchar(256);
    DECLARE @RoleDescription nvarchar(max);
    DECLARE @LegacyRoleName nvarchar(256);
    DECLARE @ResolvedRoleId uniqueidentifier;

    WHILE EXISTS (SELECT 1 FROM @Roles)
    BEGIN
        SELECT TOP (1)
            @RoleSeedId = [SeedId],
            @RoleName = [RoleName],
            @RoleDescription = [RoleDescription],
            @LegacyRoleName = [LegacyRoleName]
        FROM @Roles
        ORDER BY [RoleName];

        SET @ResolvedRoleId = (
            SELECT TOP (1) [Id]
            FROM [AspNetRoles]
            WHERE [Name] = @RoleName
               OR (@LegacyRoleName IS NOT NULL AND [Name] = @LegacyRoleName)
            ORDER BY CASE WHEN [Name] = @RoleName THEN 0 ELSE 1 END, [Id]);

        IF @ResolvedRoleId IS NULL
        BEGIN
            INSERT INTO [AspNetRoles] ([Id], [Description], [Name], [NormalizedName], [ConcurrencyStamp])
            VALUES (@RoleSeedId, @RoleDescription, @RoleName, UPPER(@RoleName), CONVERT(nvarchar(36), NEWID()));
        END
        ELSE
        BEGIN
            UPDATE [AspNetRoles]
            SET [Description] = @RoleDescription,
                [Name] = @RoleName,
                [NormalizedName] = UPPER(@RoleName)
            WHERE [Id] = @ResolvedRoleId;
        END;

        DELETE FROM @Roles
        WHERE [SeedId] = @RoleSeedId;
    END;

    DECLARE @DefaultAdminUserId uniqueidentifier = '11111111-1111-1111-1111-111111111401';

    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId])
    SELECT @DefaultAdminUserId, [role].[Id]
    FROM [AspNetRoles] AS [role]
    INNER JOIN [AspNetUsers] AS [user]
        ON [user].[Id] = @DefaultAdminUserId
    WHERE [role].[Name] IN (N'UserManagement_Admin', N'ClientAppsManagement_Admin')
      AND NOT EXISTS (
          SELECT 1
          FROM [AspNetUserRoles] AS [existing]
          WHERE [existing].[UserId] = @DefaultAdminUserId
            AND [existing].[RoleId] = [role].[Id]);

    DECLARE @RolePermissions TABLE
    (
        [RoleName] nvarchar(256) NOT NULL,
        [PermissionName] nvarchar(256) NOT NULL
    );

    INSERT INTO @RolePermissions ([RoleName], [PermissionName])
    VALUES
        (N'UserManagement_Admin', N'User.Read'),
        (N'UserManagement_Admin', N'User.Write'),
        (N'UserManagement_Admin', N'User.Delete'),
        (N'UserManagement_Editor', N'User.Read'),
        (N'UserManagement_Editor', N'User.Write'),
        (N'UserManagement_Viewer', N'User.Read'),
        (N'ClientAppsManagement_Admin', N'ClientAppsManagement.Read'),
        (N'ClientAppsManagement_Admin', N'ClientAppsManagement.Write'),
        (N'ClientAppsManagement_Admin', N'ClientAppsManagement.Delete'),
        (N'ClientAppsManagement_Editor', N'ClientAppsManagement.Read'),
        (N'ClientAppsManagement_Editor', N'ClientAppsManagement.Write'),
        (N'ClientAppsManagement_Viewer', N'ClientAppsManagement.Read');

    INSERT INTO [RbacRolePermissions] ([ApplicationRoleId], [RbacPermissionId])
    SELECT [role].[Id], [permission].[Id]
    FROM @RolePermissions AS [map]
    INNER JOIN [AspNetRoles] AS [role]
        ON [role].[Name] = [map].[RoleName]
    INNER JOIN [RbacPermission] AS [permission]
        ON [permission].[Name] = [map].[PermissionName]
    WHERE NOT EXISTS (
        SELECT 1
        FROM [RbacRolePermissions] AS [existing]
        WHERE [existing].[ApplicationRoleId] = [role].[Id]
          AND [existing].[RbacPermissionId] = [permission].[Id]);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;