export class PermissionCollection {
    static readonly SYSTEM_APPLICATION_MANAGEMENT_READ = 'System.ClientAppsManagement.Read';
    static readonly SYSTEM_APPLICATION_MANAGEMENT_WRITE = 'System.ClientAppsManagement.Write';
    static readonly SYSTEM_APPLICATION_MANAGEMENT_DELETE = 'System.ClientAppsManagement.Delete';

    static readonly APPLICATIONS = [
        PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_READ,
        PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_WRITE,
        PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_DELETE
    ];
}