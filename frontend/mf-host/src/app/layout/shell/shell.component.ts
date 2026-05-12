import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavBarComponent } from '../nav-bar/nav-bar.component';
import { SideNavComponent } from '../side-nav/side-nav.component';
import { RouterOutlet } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';
import { Subject, takeUntil } from 'rxjs';
import HostAlertBus from '../../services/host-alert-bus';
import { UserDataResponse } from '../../models/user-data-response';
import { AUTHENTICATION_TYPES } from '../../shared/consts/authentication-type.const';
import { environment } from '../../../environments/environment';
import { mapIdentityClaims } from '../../core/auth/identity-claims';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, NavBarComponent, SideNavComponent, RouterOutlet],
  templateUrl: './shell.component.html',
  styleUrls: ['./shell.component.scss']
})
export class ShellComponent implements OnInit, OnDestroy {
  private readonly oauthService = inject(OAuthService);
  private destroy$ = new Subject<void>();

  isAuthenticated = false;
  userData?: UserDataResponse;
  isCollapsed = false;
  alertMessage: string | null = null;
  alertType: string | null = null;

  ngOnInit() {
    const collapsed = localStorage.getItem('sb|sidebar-toggle') === 'true';
    this.isCollapsed = collapsed;
    document.body.classList.toggle('sb-sidenav-toggled', collapsed);

    // Initialize synchronously then react to auth events
    this.isAuthenticated = this.oauthService.hasValidAccessToken();
    this.userData = mapIdentityClaims(this.oauthService.getIdentityClaims());

    this.oauthService.events
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.isAuthenticated = this.oauthService.hasValidAccessToken();
        this.userData = mapIdentityClaims(this.oauthService.getIdentityClaims());
      });

    HostAlertBus.alerts$
      .pipe(takeUntil(this.destroy$))
      .subscribe(alert => {
        this.alertMessage = alert.message;
        this.alertType = alert.type;
      });
  }

  toggleCollapse() {
    this.isCollapsed = !this.isCollapsed;
    document.body.classList.toggle('sb-sidenav-toggled', this.isCollapsed);
    localStorage.setItem('sb|sidebar-toggle', String(this.isCollapsed));
  }

  changePassword() {
    const returnUrl = encodeURIComponent(window.location.href);
    window.location.href = `${environment.identityServerUrl}/Auth/ChangePassword?returnUrl=${returnUrl}`;
  }

  get canChangePassword(): boolean {
    return this.userData?.authenticationType !== AUTHENTICATION_TYPES.WINDOWS;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}