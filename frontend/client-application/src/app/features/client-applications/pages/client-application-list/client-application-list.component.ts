import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

interface ClientApplicationItem {
  id: string;
  clientId: string;
  displayName: string;
  type: string;
  consent: string;
}

@Component({
  selector: 'app-client-application-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './client-application-list.component.html',
  styleUrl: './client-application-list.component.scss',
})
export class ClientApplicationListComponent {
  readonly items: ClientApplicationItem[] = [
    {
      id: 'identity-admin-web',
      clientId: 'identity-admin-web',
      displayName: 'Identity Admin Web',
      type: 'confidential',
      consent: 'explicit',
    },
    {
      id: 'identity-admin-spa',
      clientId: 'identity-admin-spa',
      displayName: 'Identity Admin SPA',
      type: 'public',
      consent: 'systematic',
    },
  ];
}