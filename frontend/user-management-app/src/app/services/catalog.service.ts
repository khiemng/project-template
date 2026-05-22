import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable, switchMap } from 'rxjs';
import { ApiResult } from '../models/api-result';
import { ApplicationPermissionResponse } from '../models/application-permission-response';
import { ApplicationResponse } from '../models/application-response';
import { SharedHttpService } from '../shared/services/shared-http.service';
import { ApplicationRoleResponse } from '../models/application-role-response';

@Injectable({ providedIn: 'root' })
export class CatalogService {
  private apiUrl = `${environment.apiBaseUrl}/applications`;

  private http = inject(HttpClient);
  private sharedHttp = inject(SharedHttpService);

  getApplications(): Observable<ApiResult<ApplicationResponse[]>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers => this.http.get<ApiResult<ApplicationResponse[]>>(`${this.apiUrl}`, { headers }))
    );
  }

  getApplicationRolesByApplication(applicationId: string): Observable<ApiResult<ApplicationRoleResponse[]>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers => this.http.get<ApiResult<ApplicationRoleResponse[]>>(`${this.apiUrl}/application-roles/${applicationId}`, { headers }))
    );
  }

  getPermissionsByRole(applicationRoleId: string): Observable<ApiResult<ApplicationPermissionResponse[]>> {
      return this.sharedHttp.authHeaders$().pipe(
        switchMap(headers =>
          this.http.get<ApiResult<ApplicationPermissionResponse[]>>(`${this.apiUrl}/application-permissions/${applicationRoleId}`, { headers })
        )
      );
  }
}