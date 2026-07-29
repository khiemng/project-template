import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl } from '@angular/forms';
import { UserService } from '../../../services/user.service';
import { CommonModule } from '@angular/common';
import { SharedAuthService } from 'mf-host/SharedAuthService';
import { DecodeToken } from '../../../shared/helpers/decode-token';
import { switchMap } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { hasUserManagementWriteAccess } from '../../../shared/helpers/user-management-access';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './change-password.component.html'
})
export class ChangePasswordComponent implements OnInit {
  passwordForm!: FormGroup;
  changePasswordMessage = '';
  showLoginLink = false;
  canManageUsers = false;

  fb = inject(FormBuilder);
  userService = inject(UserService);
  sharedAuthService = inject(SharedAuthService);

  ngOnInit(): void {
    this.passwordForm = this.fb.nonNullable.group({
      currentPassword: ['', Validators.required],
      newPassword: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', Validators.required]
    }, { validators: this.passwordsMatchValidator });

    this.loadAccess();
  }

  passwordsMatchValidator(control: AbstractControl) {
    const form = control as FormGroup;
    return form.get('newPassword')?.value === form.get('confirmPassword')?.value
      ? null : { passwordMismatch: true };
  }

  changePassword() {
    if (!this.canManageUsers) {
      return;
    }

    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }
    this.changePasswordMessage = '';
    this.showLoginLink = false;
    const { currentPassword, newPassword } = this.passwordForm.value;

    this.sharedAuthService.getToken().pipe(
      switchMap(token => {
        const decodeToken = DecodeToken.decodeJwt(token);
        const userId = typeof decodeToken?.['sub'] === 'string' ? decodeToken['sub'] : '';
        return this.userService.changePassword(userId, currentPassword, newPassword);
      })
    ).subscribe({
      next: (res) => {
        console.log(res);
        this.changePasswordMessage = 'Password changed successfully. Please ';
        this.showLoginLink = true;
        this.passwordForm.reset();
      },
      error: err => {
        console.log(err);
        this.changePasswordMessage = err?.error?.message || 'Change password failed';
        this.showLoginLink = false;
      }
    });
  }

  private loadAccess() {
    this.sharedAuthService.getIdentityClaims().subscribe(claims => {
      this.canManageUsers = hasUserManagementWriteAccess(claims);

      if (!this.canManageUsers) {
        this.passwordForm.disable({ emitEvent: false });
      }
    });
  }

  logout() {
    localStorage.clear();
    sessionStorage.clear();
    window.location.href = environment.identityServerLogout;
  }
}
