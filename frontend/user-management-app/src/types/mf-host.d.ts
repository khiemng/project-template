declare module 'mf-host/SharedAuthService' {
  import { Observable } from 'rxjs';

  export class SharedAuthService {
    getToken(): Observable<string>;
    getIdentityClaims(): Observable<Record<string, unknown> | null>;
    logout(): Observable<unknown>;
  }
}

declare module 'mf-host/SharedAuthToken' {
  import type { Observable } from 'rxjs';
  import type { SharedAuthService } from 'mf-host/SharedAuthService';

  export function getHostToken(
    authService: SharedAuthService
  ): Observable<string | null>;
}

// declare module 'mf-host/AlertService' {
//   import { Observable } from 'rxjs';
//   export class AlertService {
//     alert$: Observable<{ type: string; message: string }>;
//     show(type: string, message: string): void;
//   }
// }

declare module 'mf-host/AlertBus' {
  import { AlertBus } from '@khiemng/mf-alert-contract';
  const alertBus: AlertBus;
  export default alertBus;
}

