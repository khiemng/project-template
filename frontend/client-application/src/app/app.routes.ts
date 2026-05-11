import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'applications',
  },
  {
    path: 'applications',
    loadChildren: () =>
      import('./features/client-applications/client-application.routes').then(
        (module) => module.CLIENT_APPLICATION_ROUTES,
      ),
  },
  {
    path: '**',
    redirectTo: 'applications',
  },
];