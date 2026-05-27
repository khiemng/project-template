import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { SharedHttpService } from '../shared/services/shared-http.service';
import { ApiResult } from '../models/api-result';
import { Observable, switchMap } from 'rxjs';
import { RoleAssignmentTree } from '../models/role-assignment-tree';

@Injectable({
  providedIn: 'root',
})
export class RbacService {
  private apiUrl = `${environment.apiBaseUrl}/rbac`;

  private http = inject(HttpClient);
  private sharedHttp = inject(SharedHttpService);

  getRoles() :  Observable<ApiResult<RoleAssignmentTree[]>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers => this.http.get<ApiResult<RoleAssignmentTree[]>>(`${this.apiUrl}/rbac-role-assignment-tree`, { headers }))
    );
  }
}
