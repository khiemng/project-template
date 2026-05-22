import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { OAuthService } from 'angular-oauth2-oidc';

@Component({
  selector: 'app-logout-callback',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './auth-logout-callback.component.html',
  styleUrl: './auth-logout-callback.component.scss',
})
export class AuthLogoutCallbackComponent {
  private readonly oauthService = inject(OAuthService);

  login(): void {
    this.oauthService.initCodeFlow();
  }
}