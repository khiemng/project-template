import { inject, Injectable } from '@angular/core';
import {
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
  HttpErrorResponse,
} from '@angular/common/http';
import { Observable, throwError, from } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import { OAuthService } from 'angular-oauth2-oidc';

function isInIframe(): boolean {
  try {
    return window.self !== window.top;
  } catch {
    return true;
  }
}

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  private oauthService = inject(OAuthService);

  intercept(req: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    const token = this.oauthService.getAccessToken();
    const authReq = token
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

    return next.handle(authReq).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          console.warn('[AuthInterceptor] 401 Unauthorized -> try silent refresh');

          return from(this.oauthService.refreshToken()).pipe(
            switchMap(() => {
              const newToken = this.oauthService.getAccessToken();
              if (newToken) {
                // retry request with new access token
                const retryReq = req.clone({
                  setHeaders: { Authorization: `Bearer ${newToken}` },
                });
                return next.handle(retryReq);
              } else {
                console.error('[AuthInterceptor] Refresh token expired -> redirect login');
                if (!isInIframe()) {
                  this.oauthService.initCodeFlow();
                }
                return throwError(() => error);
              }
            }),
            catchError((err) => {
              console.error('[AuthInterceptor] Silent renew failed', err);
              if (!isInIframe()) {
                this.oauthService.initCodeFlow();
              }
              return throwError(() => error);
        })
          );
        }
        return throwError(() => error);
      })
    );
  }
}
