import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { SharedAuthService } from '../../../../core/auth/shared-auth.service';
import { hasClientApplicationsWriteAccess } from '../../../../core/auth/client-applications-access';
import HostAlertBus from '../../../../services/host-alert-bus';
import { ALERT_TYPE } from '../../../../shared/consts/alert-type.const';
import { ClientApplicationsApiService } from '../../client-applications-api.service';
import {
  ClientApplicationDetail,
  CreateClientApplicationRequest,
  UpdateClientApplicationRequest,
} from '../../client-applications.models';

@Component({
  selector: 'app-client-application-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './client-application-form.component.html',
  styleUrl: './client-application-form.component.scss',
})
export class ClientApplicationFormComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly api = inject(ClientApplicationsApiService);
  private readonly sharedAuthService = inject(SharedAuthService);

  readonly applicationId = this.route.snapshot.paramMap.get('id');
  readonly isEditMode = computed(() => !!this.applicationId);
  generatedClientSecret: string | null = null;
  isLoading = false;
  isSaving = false;
  errorMessage: string | null = null;
  hasClientSecret = false;
  canManageApplications = false;

  readonly form = this.formBuilder.nonNullable.group({
    clientId: ['', [Validators.required, Validators.maxLength(200)]],
    displayName: ['', [Validators.required, Validators.maxLength(200)]],
    clientType: ['confidential', Validators.required],
    consentType: ['explicit', Validators.required],
    redirectUrisText: ['https://localhost/signin-oidc', Validators.required],
    postLogoutRedirectUrisText: ['https://localhost/signout-callback-oidc'],
    permissionsText: ['ept:authorization\nept:token\ngt:authorization_code\nrst:code\nscp:openid\nscp:profile\nscp:email\nscp:roles\nscp:offline_access'],
    requirePkce: [true],
    clientSecret: [''],
  });

  ngOnInit(): void {
    this.loadAccess();

    if (!this.isEditMode()) {
      return;
    }

    this.form.controls.clientType.disable({ emitEvent: false });
    this.loadApplication();
  }

  save(): void {
    if (!this.canManageApplications) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;
    this.generatedClientSecret = null;

    if (this.isEditMode() && this.applicationId) {
      const request = this.buildUpdateRequest();

      this.api.update(this.applicationId, request)
        .pipe(finalize(() => {
          this.isSaving = false;
        }))
        .subscribe({
          next: (result) => {
            if (!result.success) {
              this.errorMessage = result.message || 'Unable to save client application.';
              return;
            }

            HostAlertBus.emit({
              type: ALERT_TYPE.SUCCESS,
              message: result.message || 'Client application updated.',
            });
            void this.router.navigate(['/applications']);
          },
          error: (error: unknown) => {
            this.errorMessage = extractErrorMessage(error, 'Unable to save client application.');
          },
        });

      return;
    }

    const request = this.buildCreateRequest();

    this.api.create(request)
      .pipe(finalize(() => {
        this.isSaving = false;
      }))
      .subscribe({
        next: (result) => {
          if (!result.success) {
            this.errorMessage = result.message || 'Unable to save client application.';
            return;
          }

          HostAlertBus.emit({
            type: ALERT_TYPE.SUCCESS,
            message: result.message || 'Client application created.',
          });

          this.generatedClientSecret = result.data?.clientSecret
            ? result.data.clientSecret
            : null;

          if (this.generatedClientSecret) {
            this.hasClientSecret = true;
            return;
          }

          void this.router.navigate(['/applications']);
        },
        error: (error: unknown) => {
          this.errorMessage = extractErrorMessage(error, 'Unable to save client application.');
        },
      });
  }

  private loadAccess(): void {
    this.sharedAuthService.getIdentityClaims().subscribe((claims) => {
      this.canManageApplications = hasClientApplicationsWriteAccess(claims);

      if (!this.canManageApplications) {
        this.form.disable({ emitEvent: false });
      }
    });
  }

  private loadApplication(): void {
    if (!this.applicationId) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = null;

    this.api.getById(this.applicationId)
      .pipe(finalize(() => {
        this.isLoading = false;
      }))
      .subscribe({
        next: (result) => {
          if (!result.success || !result.data) {
            this.errorMessage = result.message || 'Unable to load client application.';
            return;
          }

          this.applyDetail(result.data);
        },
        error: (error: unknown) => {
          this.errorMessage = extractErrorMessage(error, 'Unable to load client application.');
        },
      });
  }

  private applyDetail(detail: ClientApplicationDetail): void {
    this.hasClientSecret = detail.hasClientSecret;
    this.form.patchValue({
      clientId: detail.clientId,
      displayName: detail.displayName,
      clientType: detail.clientType,
      consentType: detail.consentType,
      redirectUrisText: detail.redirectUris.join('\n'),
      postLogoutRedirectUrisText: detail.postLogoutRedirectUris.join('\n'),
      permissionsText: detail.permissions.join('\n'),
      requirePkce: detail.requirePkce,
      clientSecret: '',
    });
  }

  private buildUpdateRequest(): UpdateClientApplicationRequest {
    const rawValue = this.form.getRawValue();
    return {
      id: this.applicationId ?? '',
      clientId: rawValue.clientId.trim(),
      displayName: rawValue.displayName.trim(),
      consentType: rawValue.consentType,
      redirectUris: splitMultiline(rawValue.redirectUrisText),
      postLogoutRedirectUris: splitMultiline(rawValue.postLogoutRedirectUrisText),
      permissions: splitMultiline(rawValue.permissionsText),
      requirePkce: rawValue.requirePkce,
    };
  }

  private buildCreateRequest(): CreateClientApplicationRequest {
    const rawValue = this.form.getRawValue();
    return {
      ...this.buildUpdateRequest(),
      clientType: rawValue.clientType,
      clientSecret: rawValue.clientSecret.trim() || null,
    };
  }
}

function splitMultiline(value: string): string[] {
  return value
    .split(/\r?\n/)
    .map((item) => item.trim())
    .filter((item) => item.length > 0);
}

function extractErrorMessage(error: unknown, fallback: string): string {
  if (typeof error === 'object' && error !== null) {
    const candidate = error as { error?: { message?: string }; message?: string };
    return candidate.error?.message || candidate.message || fallback;
  }

  return fallback;
}