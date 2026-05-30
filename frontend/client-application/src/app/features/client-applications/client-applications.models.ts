export interface ClientApplicationListItem {
  id: string;
  clientId: string;
  displayName: string;
  clientType: string;
  consentType: string;
  hasClientSecret: boolean;
  redirectUriCount: number;
  requirePkce: boolean;
}

export interface ClientApplicationDetail {
  id: string;
  clientId: string;
  displayName: string;
  clientType: string;
  consentType: string;
  redirectUris: readonly string[];
  postLogoutRedirectUris: readonly string[];
  permissions: readonly string[];
  hasClientSecret: boolean;
  requirePkce: boolean;
}

export interface ClientApplicationPage {
  items: readonly ClientApplicationListItem[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface CreatedClientApplication {
  id: string;
  clientId: string;
  clientSecret: string | null;
}

export interface CreateClientApplicationRequest {
  clientId: string;
  displayName: string;
  clientType: string;
  consentType: string;
  redirectUris: string[];
  postLogoutRedirectUris: string[];
  permissions: string[];
  requirePkce: boolean;
  clientSecret?: string | null;
}

export interface UpdateClientApplicationRequest {
  id: string;
  clientId: string;
  displayName: string;
  consentType: string;
  redirectUris: string[];
  postLogoutRedirectUris: string[];
  permissions: string[];
  requirePkce: boolean;
}