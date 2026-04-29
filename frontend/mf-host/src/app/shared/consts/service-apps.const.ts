export class PermissionCollection {
    static readonly SYSTEM_USER_MANAGEMENT_READ = 'System.UserManagement.Read';
    static readonly SYSTEM_USER_MANAGEMENT_WRITE = 'System.UserManagement.Write';

    static readonly APPLICATIONS = [
        PermissionCollection.SYSTEM_USER_MANAGEMENT_READ,
        PermissionCollection.SYSTEM_USER_MANAGEMENT_WRITE
    ];
}