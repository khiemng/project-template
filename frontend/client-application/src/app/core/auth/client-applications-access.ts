import { PermissionCollection } from '../../shared/consts/service-apps.const';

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

export function hasClientApplicationsReadAccess(
  claims: Record<string, unknown> | null | undefined
): boolean {
  return readPermissions(claims).includes(
    PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_READ
  );
}

export function hasClientApplicationsWriteAccess(
  claims: Record<string, unknown> | null | undefined
): boolean {
  return readPermissions(claims).includes(
    PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_WRITE
  );
}

export function hasClientApplicationsDeleteAccess(
  claims: Record<string, unknown> | null | undefined
): boolean {
  return readPermissions(claims).includes(
    PermissionCollection.SYSTEM_APPLICATION_MANAGEMENT_DELETE
  );
}