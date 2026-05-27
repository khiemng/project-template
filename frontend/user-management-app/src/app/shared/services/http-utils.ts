// remote/src/app/shared/services/http-utils.ts
import { inject } from '@angular/core';
import { HttpHeaders } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { SharedAuthService } from 'mf-host/SharedAuthService';

export function authHeaders$(): Observable<HttpHeaders | undefined> {
  const auth = inject(SharedAuthService);
  return auth.getToken().pipe(
    map(token => token ? new HttpHeaders({ Authorization: `Bearer ${token}` }) : undefined)
  );
}
