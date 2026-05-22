import { Routes } from '@angular/router';

export const CLIENT_APPLICATION_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () =>
      import('./pages/client-application-list/client-application-list.component').then(
        (module) => module.ClientApplicationListComponent,
      ),
  },
  {
    path: 'create',
    loadComponent: () =>
      import('./pages/client-application-form/client-application-form.component').then(
        (module) => module.ClientApplicationFormComponent,
      ),
  },
  {
    path: 'edit/:id',
    loadComponent: () =>
      import('./pages/client-application-form/client-application-form.component').then(
        (module) => module.ClientApplicationFormComponent,
      ),
  },
];