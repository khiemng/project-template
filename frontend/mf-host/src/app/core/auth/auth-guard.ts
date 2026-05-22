import { inject, Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';
import { PermissionCollection } from '../../shared/consts/service-apps.const';
import { mapIdentityClaims } from './identity-claims';

function isInIframe(): boolean {
  try {
    return window.self !== window.top;
  } catch {
    return true; // cross-origin iframe throws → we are in an iframe
  }
}

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {

  private oauthService = inject(OAuthService);

  async canActivate(): Promise<boolean> {
    if (isInIframe()) {
      return false;
    }

    // Do not attempt to redirect when the page is in an error state
    // (e.g. chrome-error://chromewebdata/). This prevents the
    // "Unsafe attempt to load URL from chrome-error://" browser error.
    if (!['http:', 'https:'].includes(window.location.protocol)) {
      return false;
    }

    if (!this.oauthService.hasValidAccessToken()) {
      this.oauthService.initCodeFlow();
      return false;
    }

    return true;
  }
}

@Injectable({ providedIn: 'root' })
export class IdentityAdminGroupGuard implements CanActivate {

  private oauthService = inject(OAuthService);
  private router = inject(Router);

  async canActivate(): Promise<boolean> {
    if (isInIframe()) {
      return false;
    }

    if (!['http:', 'https:'].includes(window.location.protocol)) {
      return false;
    }

    if (!this.oauthService.hasValidAccessToken()) {
      this.oauthService.initCodeFlow();
      return false;
    }

    const userData = mapIdentityClaims(this.oauthService.getIdentityClaims());
    const hasPermission = userData?.permissions?.includes(PermissionCollection.SYSTEM_USER_MANAGEMENT_READ);

    if (!hasPermission) {
      this.router.navigate(['/access-denied']);
      return false;
    }

    return true;
  }
}

@Injectable({ providedIn: 'root' })
export class ClientApplicationManagementGuard implements CanActivate {

  private oauthService = inject(OAuthService);
  private router = inject(Router);

  async canActivate(): Promise<boolean> {
    if (isInIframe()) {
      return false;
    }

    if (!['http:', 'https:'].includes(window.location.protocol)) {
      return false;
    }

    if (!this.oauthService.hasValidAccessToken()) {
      this.oauthService.initCodeFlow();
      return false;
    }

    const userData = mapIdentityClaims(this.oauthService.getIdentityClaims());
    const hasPermission = userData?.permissions?.some(permission =>
      PermissionCollection.CLIENT_APPLICATIONS.includes(permission)) ?? false;

    if (!hasPermission) {
      this.router.navigate(['/access-denied']);
      return false;
    }

    return true;
  }
}
