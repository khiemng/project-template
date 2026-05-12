import { ApplicationConfig, provideZoneChangeDetection, importProvidersFrom, APP_INITIALIZER } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptorsFromDi, HTTP_INTERCEPTORS } from '@angular/common/http';
import { OAuthModule, OAuthService, AuthConfig } from 'angular-oauth2-oidc';
import { routes } from './app.routes';
import { AuthInterceptor } from './core/auth/auth-interceptor';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { environment } from '../environments/environment';
import { hasPermissionClaims } from './core/auth/identity-claims';

function isInIframe(): boolean {
  try {
    return window.self !== window.top;
  } catch {
    return true; // cross-origin iframe
  }
}

export const authConfig: AuthConfig = {
  issuer: environment.identityServerUrl,
  redirectUri: window.location.origin + '/auth/callback',
  postLogoutRedirectUri: window.location.origin + '/logout-information',
  clientId: 'mf-host',
  scope: 'openid profile email offline_access roles',
  responseType: 'code',
  useSilentRefresh: false,
  showDebugInformation: false,
  sessionChecksEnabled: false,
  timeoutFactor: 0.75,
  strictDiscoveryDocumentValidation: false,
  skipIssuerCheck: true,
};

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(withInterceptorsFromDi()),
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },
    importProvidersFrom(OAuthModule.forRoot()),
    {
      provide: APP_INITIALIZER,
      useFactory: (oauthService: OAuthService) => async () => {
        if (isInIframe()) {
          return;
        }
        if (!['http:', 'https:'].includes(window.location.protocol)) {
          return;
        }
        oauthService.configure(authConfig);
        await oauthService.loadDiscoveryDocumentAndTryLogin();

        if (oauthService.hasValidAccessToken() && !hasPermissionClaims(oauthService.getIdentityClaims())) {
          await oauthService.loadUserProfile();
        }
      },
      deps: [OAuthService],
      multi: true,
    },
    importProvidersFrom(BrowserAnimationsModule),
  ]
};
