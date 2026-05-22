import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';
import { hasPermissionClaims } from '../core/auth/identity-claims';

@Component({
  selector: 'app-auth-callback',
  standalone: true,
  imports: [],
  templateUrl: './auth-callback.component.html',
  styleUrl: './auth-callback.component.scss'
})
export class AuthCallbackComponent implements OnInit {
  private oauthService = inject(OAuthService);
  private router = inject(Router);

  async ngOnInit() {
    try {
      await this.oauthService.tryLoginCodeFlow();

      if (this.oauthService.hasValidAccessToken() && !hasPermissionClaims(this.oauthService.getIdentityClaims())) {
        await this.oauthService.loadUserProfile();
      }
    } catch (error) {
      console.error('[AuthCallbackComponent] Failed to complete auth callback', error);
    }

    if (this.oauthService.hasValidAccessToken()) {
      this.router.navigate(['']);
    } else {
      this.router.navigate(['access-denied']);
    }
  }
}
