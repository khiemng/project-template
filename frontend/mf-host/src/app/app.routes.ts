import { Routes } from '@angular/router';
import { loadRemoteModule } from '@angular-architects/module-federation';
import { AuthGuard, ClientApplicationManagementGuard, IdentityAdminGroupGuard } from './core/auth/auth-guard';
import { AuthCallbackComponent } from './auth-callback/auth-callback.component';
import { AuthLogoutCallbackComponent } from './auth-logout-callback/auth-logout-callback.component';
import { environment } from '../environments/environment';

export const routes: Routes = [
  {
    path: 'logout-information',
    pathMatch: 'full',
    component: AuthLogoutCallbackComponent,
  },
  {
    path: 'logout-callback',
    pathMatch: 'full',
    redirectTo: 'logout-information',
  },
  {
    path: 'auth/callback',
    pathMatch: 'full',
    component: AuthCallbackComponent,
  },
  {
    path: 'user-activation-success',
    loadComponent: () =>
      import('./auth/user-activation-success/user-activation-success.component')
        .then(m => m.UserActivationSuccessComponent),
  },
  {
    path: 'access-denied',
    loadComponent: () =>
      import('./access-denied/access-denied.component').then(m => m.AccessDeniedComponent),
  },

  // Shell (protected) routes
  {
    path: '',
    canActivate: [AuthGuard],
    loadComponent: () =>
      import('./layout/shell/shell.component').then(m => m.ShellComponent),
    children: [
      // Default home inside shell
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./home/home.component').then(m => m.HomeComponent),
      },

      {
        path: 'user-management',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.userManagementRemoteEntry,
            exposedModule: './UserManagement',
          }).then(m => m.UserListComponent),
      },

      // Users
      {
        path: 'users',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.userManagementRemoteEntry,
            exposedModule: './UserList',
          }).then(m => m.UserListComponent),
        canActivate: [AuthGuard, IdentityAdminGroupGuard],
      },
      {
        path: 'users/create',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.userManagementRemoteEntry,
            exposedModule: './UserForm',
          }).then(m => m.UserFormComponent),
        canActivate: [AuthGuard, IdentityAdminGroupGuard],
      },
      {
        path: 'users/edit/:id',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.userManagementRemoteEntry,
            exposedModule: './UserForm',
          }).then(m => m.UserFormComponent),
        canActivate: [AuthGuard, IdentityAdminGroupGuard],
      },
      {
        path: 'my-profile',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.userManagementRemoteEntry,
            exposedModule: './UserProfile',
          }).then(m => m.UserProfileComponent),
        canActivate: [AuthGuard],
      },
      {
        path: 'users/change-password',  
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.userManagementRemoteEntry,
            exposedModule: './UserChangePassword',
          }).then(m => m.ChangePasswordComponent),
        canActivate: [AuthGuard],
      },
      {
        path: 'applications',
        loadChildren: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.clientApplicationRemoteEntry,
            exposedModule: './ClientApplicationRoutes',
          }).then(m => m.CLIENT_APPLICATION_ROUTES),
        canActivate: [AuthGuard, ClientApplicationManagementGuard],
      },
      {
        path: 'applications/create',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.clientApplicationRemoteEntry,
            exposedModule: './ClientApplicationForm',
          }).then(m => m.ClientApplicationFormComponent),
        canActivate: [AuthGuard, ClientApplicationManagementGuard],
      },
      {
        path: 'applications/edit/:id',
        loadComponent: () =>
          loadRemoteModule({
            type: 'module',
            remoteEntry: environment.clientApplicationRemoteEntry,
            exposedModule: './ClientApplicationForm',
          }).then(m => m.ClientApplicationFormComponent),
        canActivate: [AuthGuard, ClientApplicationManagementGuard],
      },
    ],
  },

  // Fallback: go to shell root (which loads HomeComponent)
  { path: '**', redirectTo: '' },
];