import { UserDataResponse } from '../../models/user-data-response';

type IdentityClaims = Record<string, unknown> | null | undefined;

function readString(value: unknown, fallback = ''): string {
  return typeof value === 'string' ? value : fallback;
}

function readStringArray(value: unknown): string[] {
  if (Array.isArray(value)) {
    return value.filter((entry): entry is string => typeof entry === 'string');
  }

  if (typeof value === 'string' && value.length > 0) {
    return [value];
  }

  return [];
}

export function mapIdentityClaims(claims: IdentityClaims): UserDataResponse | undefined {
  if (!claims) {
    return undefined;
  }

  return {
    sub: readString(claims['sub']),
    name: readString(claims['name']),
    email: readString(claims['email']),
    fullName: readString(claims['fullName'] ?? claims['full_name'] ?? claims['name']),
    authenticationType: readString(claims['authenticationType'] ?? claims['AuthenticationType']),
    permissions: readStringArray(claims['permissions'] ?? claims['Permissions']),
  };
}

export function hasPermissionClaims(claims: IdentityClaims): boolean {
  return (mapIdentityClaims(claims)?.permissions.length ?? 0) > 0;
}