import { hasPermissionClaims, mapIdentityClaims } from './identity-claims';

describe('mapIdentityClaims', () => {
  it('should map uppercase backend claim names to the frontend user model', () => {
    const userData = mapIdentityClaims({
      sub: 'user-1',
      name: 'admin',
      email: 'admin@example.com',
      fullName: 'Admin User',
      AuthenticationType: 'Local',
      Permissions: ['System.UserManagement.Read'],
    });

    expect(userData).toEqual({
      sub: 'user-1',
      name: 'admin',
      email: 'admin@example.com',
      fullName: 'Admin User',
      authenticationType: 'Local',
      permissions: ['System.UserManagement.Read'],
    });
  });

  it('should normalize a single permission string into an array', () => {
    const userData = mapIdentityClaims({
      Permissions: 'System.UserManagement.Read',
    });

    expect(userData?.permissions).toEqual(['System.UserManagement.Read']);
  });

  it('should detect when permission claims are missing', () => {
    expect(hasPermissionClaims({ sub: 'user-1' })).toBeFalse();
    expect(hasPermissionClaims({ Permissions: ['System.UserManagement.Read'] })).toBeTrue();
  });
});