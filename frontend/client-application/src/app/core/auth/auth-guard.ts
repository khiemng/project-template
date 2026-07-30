import { inject, Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';
import { hasClientApplicationsReadAccess } from './client-applications-access';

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

    const claims = this.oauthService.getIdentityClaims() as Record<string, unknown> | null;
    const hasPermission = hasClientApplicationsReadAccess(claims);

    if (!hasPermission) {
      this.router.navigate(['/access-denied']);
      return false;
    }

    return true;
  }
}
