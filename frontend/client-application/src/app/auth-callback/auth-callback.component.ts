import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';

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

  ngOnInit() {
    if (this.oauthService.hasValidAccessToken()) {
      this.router.navigate(['']);
    } else {
      this.router.navigate(['access-denied']);
    }
  }
}
