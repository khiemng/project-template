export class PermissionCollection {
    static readonly SYSTEM_USER_MANAGEMENT_READ = 'System.UserManagement.Read';
    static readonly SYSTEM_USER_MANAGEMENT_WRITE = 'System.UserManagement.Write';
    static readonly SYSTEM_APPLICATION_MANAGEMENT_READ = 'System.ClientAppsManagement.Read';
    static readonly SYSTEM_APPLICATION_MANAGEMENT_WRITE = 'System.ClientAppsManagement.Write';
    static readonly SYSTEM_APPLICATION_MANAGEMENT_DELETE = 'System.ClientAppsManagement.Delete';

    static readonly APPLICATIONS = [
        PermissionCollection.SYSTEM_USER_MANAGEMENT_READ,
        PermissionCollection.SYSTEM_USER_MANAGEMENT_WRITE
    ];

    static readonly CLIENT_APPLICATIONS = [
        PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_READ,
        PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_WRITE,
        PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_DELETE
    ];
}