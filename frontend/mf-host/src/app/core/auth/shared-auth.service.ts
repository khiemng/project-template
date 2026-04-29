import { inject, Injectable } from '@angular/core';
import { OAuthService } from 'angular-oauth2-oidc';
import { Observable, of, from } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SharedAuthService {

  private oauthService = inject(OAuthService);

  getToken(): Observable<string> {
    return of(this.oauthService.getAccessToken());
  }

  logout(): Observable<unknown> {
    return from(this.oauthService.revokeTokenAndLogout());
  }
}