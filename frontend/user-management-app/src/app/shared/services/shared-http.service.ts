import { HttpHeaders } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { SharedAuthService } from 'mf-host/SharedAuthService';
import { Observable, map } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SharedHttpService {

  private auth = inject(SharedAuthService);

  authHeaders$(): Observable<HttpHeaders | undefined> {
    return this.auth.getToken().pipe(
      map(token => token ? new HttpHeaders({ Authorization: `Bearer ${token}` }) : undefined)
    );
  }
}
