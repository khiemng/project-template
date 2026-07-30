import { inject, Injectable } from '@angular/core';
import { OAuthService } from 'angular-oauth2-oidc';
import { Observable, defer, from, of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SharedAuthService {

  private oauthService = inject(OAuthService);

  getToken(): Observable<string> {
    return of(this.oauthService.getAccessToken());
  }

  getIdentityClaims(): Observable<Record<string, unknown> | null> {
    return of(this.oauthService.getIdentityClaims() as Record<string, unknown> | null);
  }

  logout(): Observable<unknown> {
    return defer(() => {
      if (this.oauthService.revocationEndpoint) {
        return from(this.oauthService.revokeTokenAndLogout({}, true));
      }

      this.oauthService.logOut();
      return of(undefined);
    });
  }
}