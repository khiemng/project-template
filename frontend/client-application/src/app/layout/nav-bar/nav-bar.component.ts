import { Component, ElementRef, EventEmitter, HostListener, inject, Output } from '@angular/core';
import { UserDataResponse } from '../../models/user-data-response';
import { AUTHENTICATION_TYPES } from '../../shared/consts/authentication-type.const';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { OAuthService } from 'angular-oauth2-oidc';

@Component({
  selector: 'app-nav-bar',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './nav-bar.component.html',
  styleUrls: ['./nav-bar.component.scss']
})
export class NavBarComponent {
  @Output() sidebarToggle = new EventEmitter<void>();
  isDropdownOpen = false;
  private readonly elementRef = inject(ElementRef);
  private readonly oauthService = inject(OAuthService);
  private readonly router = inject(Router);
  userData?: UserDataResponse;

  toggleDropdown() {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  closeDropdown() {
    this.isDropdownOpen = false;
  }

  logout(event?: Event) {
    event?.preventDefault();
    this.isDropdownOpen = false;

    const clientId = 'mf-host';
    const postLogoutRedirect = `${window.location.origin}/logout-callback`;
    const idTokenHint = this.oauthService.getIdToken();

    localStorage.clear();
    sessionStorage.clear();

    const params = new URLSearchParams({
      client_id: clientId,
      id_token_hint: idTokenHint ?? '',
      post_logout_redirect_uri: postLogoutRedirect,
    });

    console.log(`${environment.identityServerUrl}/auth/signout?${params.toString()}`);
    window.location.href = `${environment.identityServerUrl}/auth/signout?${params.toString()}`;
  }

  changePassword() {
    const returnUrl = encodeURIComponent(window.location.href);
    window.location.href = `${environment.identityServerUrl}/Auth/ChangePassword?returnUrl=${returnUrl}`;
  }

  get canChangePassword(): boolean {
    return this.userData?.authenticationType !== AUTHENTICATION_TYPES.WINDOWS;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const clickedInside = this.elementRef.nativeElement.contains(event.target);
    if (!clickedInside && this.isDropdownOpen) {
      this.isDropdownOpen = false;
    }
  }
}