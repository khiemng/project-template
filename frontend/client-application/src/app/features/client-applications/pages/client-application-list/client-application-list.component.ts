import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { SharedAuthService } from '../../../../core/auth/shared-auth.service';
import {
  hasClientApplicationsDeleteAccess,
  hasClientApplicationsWriteAccess,
} from '../../../../core/auth/client-applications-access';
import HostAlertBus from '../../../../services/host-alert-bus';
import { ALERT_TYPE } from '../../../../shared/consts/alert-type.const';
import { ClientApplicationsApiService } from '../../client-applications-api.service';
import { ClientApplicationListItem } from '../../client-applications.models';

@Component({
  selector: 'app-client-application-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './client-application-list.component.html',
  styleUrl: './client-application-list.component.scss',
})
export class ClientApplicationListComponent implements OnInit {
  private readonly api = inject(ClientApplicationsApiService);
  private readonly sharedAuthService = inject(SharedAuthService);

  items: readonly ClientApplicationListItem[] = [];
  isLoading = false;
  isDeletingId: string | null = null;
  errorMessage: string | null = null;
  canCreateApplications = false;
  canDeleteApplications = false;

  ngOnInit(): void {
    this.loadAccess();
    this.loadApplications();
  }

  loadApplications(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.api.getAll()
      .pipe(finalize(() => {
        this.isLoading = false;
      }))
      .subscribe({
        next: (result) => {
          if (!result.success) {
            this.items = [];
            this.errorMessage = result.message || 'Unable to load client applications.';
            return;
          }

          this.items = result.data?.items ?? [];
        },
        error: (error: unknown) => {
          this.items = [];
          this.errorMessage = extractErrorMessage(error, 'Unable to load client applications.');
        },
      });
  }

  deleteApplication(item: ClientApplicationListItem): void {
    if (!this.canDeleteApplications) {
      return;
    }

    const confirmed = window.confirm(`Delete client application "${item.displayName}" (${item.clientId})?`);
    if (!confirmed) {
      return;
    }

    this.isDeletingId = item.id;
    this.errorMessage = null;

    this.api.delete(item.id)
      .pipe(finalize(() => {
        this.isDeletingId = null;
      }))
      .subscribe({
        next: (result) => {
          if (!result.success) {
            this.errorMessage = result.message || 'Unable to delete client application.';
            return;
          }

          HostAlertBus.emit({
            type: ALERT_TYPE.SUCCESS,
            message: result.message || 'Client application deleted.',
          });

          this.items = this.items.filter((application) => application.id !== item.id);
        },
        error: (error: unknown) => {
          this.errorMessage = extractErrorMessage(error, 'Unable to delete client application.');
        },
      });
  }

  private loadAccess(): void {
    this.sharedAuthService.getIdentityClaims().subscribe((claims) => {
      this.canCreateApplications = hasClientApplicationsWriteAccess(claims);
      this.canDeleteApplications = hasClientApplicationsDeleteAccess(claims);
    });
  }
}

function extractErrorMessage(error: unknown, fallback: string): string {
  if (typeof error === 'object' && error !== null) {
    const candidate = error as { error?: { message?: string }; message?: string };
    return candidate.error?.message || candidate.message || fallback;
  }

  return fallback;
}