import { AfterViewInit, Component, inject, OnDestroy, OnInit } from '@angular/core';
import { trigger, state, style, transition, animate } from '@angular/animations';
import { RouterLink, RouterLinkActive, RouterOutlet } from "@angular/router";
import { CommonModule, NgClass } from '@angular/common';
import { UserDataResponse } from '../../models/user-data-response';
import { OAuthService } from 'angular-oauth2-oidc';
import { Subject, takeUntil } from 'rxjs';
import { PermissionCollection } from '../../shared/consts/service-apps.const';
import { AlertPayload } from '@khiemng/mf-alert-contract';
import HostAlertBus  from '../../services/host-alert-bus';
import { mapIdentityClaims } from '../../core/auth/identity-claims';

// Add a type declaration for bootstrap.Collapse
declare let bootstrap: {
  Collapse: new (element: Element, options?: { toggle?: boolean }) => unknown;
};

@Component({
  selector: 'app-side-nav',
  standalone: true,
  imports: [RouterOutlet, NgClass, CommonModule, RouterLinkActive, RouterLink],
  templateUrl: './side-nav.component.html',
  styleUrl: './side-nav.component.scss',
  animations: [
    trigger('collapseExpand', [
      state('collapsed', style({ height: '0', overflow: 'hidden', opacity: 0 })),
      state('expanded', style({ height: '*', overflow: 'hidden', opacity: 1 })),
      transition('collapsed <=> expanded', [
        animate('250ms cubic-bezier(0.4,0.0,0.2,1)')
      ])
    ])
  ]
})
export class SideNavComponent implements OnInit, AfterViewInit, OnDestroy {
  
  isCollapsed = false;
  isCollapsedLayouts = false;
  isCollapsedApplications = false;
  isCollapsedPages = false;
  isCollapsedAuth = false;
  isCollapsedError = false;
  private readonly oauthService = inject(OAuthService);
  private destroy$ = new Subject<void>();
  userData?: UserDataResponse;
  isAuthenticated = false;
  alertMessage: string | null = null;
  canShowUserManagement?: boolean;
  canShowClientApplications?: boolean;
  alertType: string | null = null;
  alert?: AlertPayload;

  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
    document.body.classList.toggle('sb-sidenav-toggled', this.isCollapsed);
    localStorage.setItem('sb|sidebar-toggle', String(this.isCollapsed));
  }

  ngOnInit() {
    this.checkUserCanAccessServiceApp();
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
    .subscribe({
      next: (alert) => {
        this.alert = alert;
        this.alertMessage = alert.message;
        this.alertType = alert.type;
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  ngAfterViewInit() {
    const collapseElements = document.querySelectorAll('.collapse');
    collapseElements.forEach((el: unknown) => {
      new bootstrap.Collapse(el as Element, { toggle: false });
    });
  }

  toggleCollapse(key: string) {
    switch (key) {
      case 'layouts':
        this.isCollapsedLayouts = !this.isCollapsedLayouts;
        break;
      case 'pages':
        this.isCollapsedPages = !this.isCollapsedPages;
        break;
      case 'applications':
        this.isCollapsedApplications = !this.isCollapsedApplications;
        break;
      case 'auth':
        this.isCollapsedAuth = !this.isCollapsedAuth;
        break;
    }
  }

  closeAlert() {
    this.alertMessage = null;
    this.alertType = null;
  }

  checkUserCanAccessServiceApp(): void {
    const updatePermission = () => {
      if (!this.oauthService.hasValidAccessToken()) {
        this.canShowUserManagement = false;
        this.canShowClientApplications = false;
        return;
      }
      const userData = mapIdentityClaims(this.oauthService.getIdentityClaims());
      this.canShowUserManagement =
        userData?.permissions?.includes(PermissionCollection.SYSTEM_USER_MANAGEMENT_READ) ?? false;
      this.canShowClientApplications =
        userData?.permissions?.some(permission => PermissionCollection.CLIENT_APPLICATIONS.includes(permission)) ?? false;
    };

    updatePermission();

    this.oauthService.events
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => updatePermission());
  }

  get layoutsCollapseState() {
    return this.isCollapsedLayouts ? 'expanded' : 'collapsed';
  }

  get pagesCollapseState() {
    return this.isCollapsedPages ? 'expanded' : 'collapsed';
  }

  get applicationsCollapseState() {
    return this.isCollapsedApplications ? 'expanded' : 'collapsed';
  }

  get authCollapseState() {
    return this.isCollapsedAuth ? 'expanded' : 'collapsed';
  }

}
