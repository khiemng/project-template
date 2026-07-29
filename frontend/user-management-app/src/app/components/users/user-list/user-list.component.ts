import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { UserDto } from '../../../models/user-dto';
import { UserService } from '../../../services/user.service';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ALERT_TYPE } from '@khiemng/mf-alert-contract';
import { emitAlert } from '../../../shared/services/alert-client.service';
import { SharedAuthService } from 'mf-host/SharedAuthService';
import { hasUserManagementWriteAccess } from '../../../shared/helpers/user-management-access';

interface BootstrapModalInstance {
  hide(): void;
  show(): void;
}

interface BootstrapModalConstructor {
  new (element: HTMLElement): BootstrapModalInstance;
  getInstance(element: HTMLElement): BootstrapModalInstance | null;
}

interface BootstrapWindow extends Window {
  bootstrap?: {
    Modal: BootstrapModalConstructor;
  };
}

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './user-list.component.html'
})
export class UserListComponent implements OnInit {
  users: UserDto[] = [];
  isLoading = false;
  loadError = '';
  deleteError = '';
  confirmModalOpen = false;
  pendingDeleteId: string | null = null;
  canManageUsers = false;
  private destroyRef = inject(DestroyRef);
  private userService = inject(UserService);
  private router = inject(Router);
  private sharedAuthService = inject(SharedAuthService);
  private bootstrapWindow = window as BootstrapWindow;

  ngOnInit() {
    this.loadAccess();
    this.loadUsers();
  }

  loadUsers() {
    this.isLoading = true;
    this.loadError = '';
    this.userService.getAll()
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      next: res => {
        this.users = res.data;
        this.isLoading = false;
      },
      error: (res) => {
        this.isLoading = false;
        emitAlert({
          type: ALERT_TYPE.ERROR,
          message: res.message,
        });
      }
    });
  }

  deleteUser(id: string) {
    if (!this.canManageUsers) {
      return;
    }

    this.openConfirmModal(id);
  }

  openConfirmModal(id: string) {
    if (!this.canManageUsers) {
      return;
    }

    this.pendingDeleteId = id;
    this.confirmModalOpen = true;
    const el = document.getElementById('confirmDeleteModal') as HTMLElement | null;
    const modalApi = this.bootstrapWindow.bootstrap?.Modal;

    if (el && modalApi) {
      const modal = new modalApi(el);
      modal.show();
    }
  }

  closeConfirmModal() {
    const el = document.getElementById('confirmDeleteModal') as HTMLElement | null;
    const modalApi = this.bootstrapWindow.bootstrap?.Modal;

    if (el && modalApi) {
      const instance = modalApi.getInstance(el) || new modalApi(el);
      instance.hide();
    }
    this.pendingDeleteId = null;
    this.confirmModalOpen = false;
  }

  confirmDelete() {
    if (!this.canManageUsers || !this.pendingDeleteId) return;
    this.deleteError = '';
    const id = this.pendingDeleteId;
    this.userService.delete(id).subscribe({
      next: (res) => {
        this.closeConfirmModal();
        this.loadUsers();
        emitAlert({
          type: ALERT_TYPE.SUCCESS,
          message: res.message,
        });
      },
      error: (res) => {
        this.closeConfirmModal();
        emitAlert({
          type: ALERT_TYPE.ERROR,
          message: res.message,
        });
      }
    });
  }

  editUser(id: string) {
    this.router.navigate(['/users/edit', id]);
  }

  addUser() {
    if (!this.canManageUsers) {
      return;
    }

    this.router.navigate(['/users/create']);
  }

  private loadAccess() {
    this.sharedAuthService.getIdentityClaims().subscribe(claims => {
      this.canManageUsers = hasUserManagementWriteAccess(claims);
    });
  }
}
