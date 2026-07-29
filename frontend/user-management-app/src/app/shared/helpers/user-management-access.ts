const USER_MANAGEMENT_WRITE_PERMISSION = 'System.UserManagement.Write';

function readPermissions(claims: Record<string, unknown> | null | undefined): string[] {
  if (!claims) {
    return [];
  }

  const permissions = claims['permissions'] ?? claims['Permissions'];

  if (Array.isArray(permissions)) {
    return permissions.filter(
      (permission): permission is string => typeof permission === 'string'
    );
  }

  if (typeof permissions === 'string' && permissions.length > 0) {
    return [permissions];
  }

  return [];
}

export function hasUserManagementWriteAccess(
  claims: Record<string, unknown> | null | undefined
): boolean {
  return readPermissions(claims).includes(
    USER_MANAGEMENT_WRITE_PERMISSION
  );
}
