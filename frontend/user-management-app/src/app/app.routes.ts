import { Routes } from '@angular/router';
import { UserFormComponent } from './components/users/user-form/user-form.component';
import { UserListComponent } from './components/users/user-list/user-list.component';
import { UserProfileComponent } from './components/users/user-profile/user-profile.component';
import { ChangePasswordComponent } from './components/users/change-password/change-password.component';

export const routes: Routes = [
  { path: 'users', component: UserListComponent },
  { path: 'users/create', component: UserFormComponent },
  { path: 'users/edit/:id', component: UserFormComponent },
  { path: 'users/profile', component: UserProfileComponent },
  { path: 'users/change-password', component: ChangePasswordComponent },
  { path: '', redirectTo: 'users', pathMatch: 'full' }
];
