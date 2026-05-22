import { CommonModule } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-client-application-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './client-application-form.component.html',
  styleUrl: './client-application-form.component.scss',
})
export class ClientApplicationFormComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);

  readonly applicationId = this.route.snapshot.paramMap.get('id');
  readonly isEditMode = computed(() => !!this.applicationId);

  readonly form = this.formBuilder.nonNullable.group({
    clientId: ['', [Validators.required, Validators.maxLength(200)]],
    displayName: ['', [Validators.required, Validators.maxLength(200)]],
    clientType: ['confidential', Validators.required],
    consentType: ['explicit', Validators.required],
    redirectUri: ['https://localhost/signin-oidc', Validators.required],
  });
}