import { Component, OnInit, ViewChild, ElementRef, inject } from '@angular/core';
import { UserService } from '../../../services/user.service';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SharedAuthService } from 'mf-host/SharedAuthService';
import { DecodeToken } from '../../../shared/helpers/decode-token';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { UpdateProfileRequest } from '../../../models/user-profile-request';
import { UserProfileDto } from '../../../models/user-profile-dto';
import { environment } from '../../../../environments/environment';
import { UserDataDto } from '../../../models/user-data-dto';
import { emitAlert } from '../../../shared/services/alert-client.service';
import { ALERT_TYPE } from '@khiemng/mf-alert-contract';
import { hasUserManagementWriteAccess } from '../../../shared/helpers/user-management-access';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.scss'
})
export class UserProfileComponent implements OnInit {

  userData?: UserDataDto;
  profileForm!: FormGroup;
  isLoading = false;
  isSaving = false;
  userProfile?: UserProfileDto;

  avatarUploading = false;
  avatarError = '';
  avatarPreview?: string;
  avatarDisplayUrl?: string;
  avatarFile?: File;

  currentUserId?: string;
  canManageUsers = false;

  readonly defaultAvatar = 'https://placehold.co/120x120?text=Avatar';

  @ViewChild('avatarInput') avatarInput!: ElementRef<HTMLInputElement>;

  fb = inject(FormBuilder);
  userService = inject(UserService);
  sharedAuthService = inject(SharedAuthService);

  ngOnInit(): void {

    this.profileForm = this.fb.group({
      userName: [{ value: '', disabled: true }],
      firstName: [''],
      lastName: [''],
      email: ['', [Validators.required, Validators.email]],
    });

    this.loadAccess();
    this.getUserInfo();
  }

  getUserInfo() {
    this.isLoading = true;
    this.sharedAuthService.getToken().subscribe(token => {
      const decodeToken = DecodeToken.decodeJwt(token);
      const userId = typeof decodeToken?.['sub'] === 'string' ? decodeToken['sub'] : undefined;
      if (!userId) { this.isLoading = false; return; }
      this.userService.getCurrentProfile(userId).subscribe({
        next: res => {
          console.log(res);
          this.userProfile = res.data;
          this.profileForm.patchValue({
            userName: res.data.username,
            firstName: res.data.firstName,
            lastName: res.data.lastName,
            email: res.data.email,
          });
          this.currentUserId = res.data.id;
          this.loadAvatar(res.data.avatarUrl ?? '');
          this.isLoading = false;
        },
        error: () => this.isLoading = false
      });
    });
  }

  private loadAvatar(avatarFileName: string) {
    if (!avatarFileName) {
      this.avatarDisplayUrl = this.defaultAvatar;
      return;
    }

    this.avatarDisplayUrl = `${environment.uploadServer}/uploads/avatars/${avatarFileName}`;
  }

  triggerAvatarInput() {
    if (!this.canManageUsers) {
      return;
    }

    this.avatarInput.nativeElement.click();
  }

  onAvatarSelected(evt: Event) {
    if (!this.canManageUsers) {
      return;
    }

    const input = evt.target as HTMLInputElement;
    if (!input.files?.length) return;
    const file = input.files[0];
    if (!/^image\//.test(file.type)) { this.avatarError = 'File must be an image'; return; }
    if (file.size > 2 * 1024 * 1024) { this.avatarError = 'Image size > 2MB'; return; }
    this.avatarError = '';
    this.avatarFile = file;
    const reader = new FileReader();
    reader.onload = () => this.avatarPreview = reader.result as string;
    reader.readAsDataURL(file);
  }

  uploadAvatar() {
    if (!this.canManageUsers) return;
    if (!this.currentUserId || !this.avatarFile) return;
    this.avatarUploading = true;
    this.userService.uploadAvatar(this.currentUserId, this.avatarFile).subscribe({
      next: data => {
        this.loadAvatar(data.data.avatarUrl);
        this.avatarUploading = false;
        this.avatarPreview = undefined;
        this.avatarFile = undefined;
        emitAlert({ type: ALERT_TYPE.SUCCESS, message: `Uploaded avatar successfully.` });
      },
      error: () => {
        this.avatarError = 'Upload failed';
        this.avatarUploading = false;
      }
    });
  }

  cancelAvatar() {
    this.avatarPreview = undefined;
    this.avatarFile = undefined;
    this.avatarError = '';
  }

  deleteAvatar() {
    if (!this.canManageUsers) return;
    if (!this.currentUserId) return;
    this.avatarUploading = true;
    this.userService.deleteAvatar(this.currentUserId).subscribe({
      next: () => {
        this.avatarDisplayUrl = this.defaultAvatar;
        this.avatarUploading = false;
        this.avatarPreview = undefined;
        this.avatarFile = undefined;
        this.avatarError = '';
        emitAlert({ type: ALERT_TYPE.SUCCESS, message: 'Deleted avatar successfully.' });
      },
      error: () => {
        this.avatarError = 'Delete avatar failed';
        this.avatarUploading = false;
      }
    });
  }

  updateProfile() {
    if (!this.canManageUsers) {
      return;
    }

    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;

    const v = this.profileForm.value;
    const req: UpdateProfileRequest = {
      id: this.currentUserId!,
      firstName: v.firstName,
      lastName: v.lastName,
      email: v.email
    };

    this.userService.updateProfile(req).subscribe({
      next: (res) => {
        this.isSaving = false;
        emitAlert({ type: ALERT_TYPE.SUCCESS, message: res.message });
      },
      error: (res) => {
        this.isSaving = false;
        emitAlert({ type: ALERT_TYPE.ERROR, message: res.message });
      }
    });
  }

  private loadAccess() {
    this.sharedAuthService.getIdentityClaims().subscribe(claims => {
      this.canManageUsers = hasUserManagementWriteAccess(claims);

      if (!this.canManageUsers) {
        this.profileForm.disable({ emitEvent: false });
      }
    });
  }

}
