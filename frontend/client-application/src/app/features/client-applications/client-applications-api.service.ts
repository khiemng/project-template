import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResult } from '../../models/api-result';
import {
  ClientApplicationDetail,
  ClientApplicationPage,
  CreateClientApplicationRequest,
  CreatedClientApplication,
  UpdateClientApplicationRequest,
} from './client-applications.models';

@Injectable({ providedIn: 'root' })
export class ClientApplicationsApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl.replace(/\/+$/, '')}/client-applications`;

  getAll(page = 1, pageSize = 100, search = ''): Observable<ApiResult<ClientApplicationPage>> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (search.trim().length > 0) {
      params = params.set('search', search.trim());
    }

    return this.http.get<ApiResult<ClientApplicationPage>>(this.apiUrl, { params });
  }

  getById(id: string): Observable<ApiResult<ClientApplicationDetail>> {
    return this.http.get<ApiResult<ClientApplicationDetail>>(`${this.apiUrl}/${id}`);
  }

  create(payload: CreateClientApplicationRequest): Observable<ApiResult<CreatedClientApplication>> {
    return this.http.post<ApiResult<CreatedClientApplication>>(this.apiUrl, payload);
  }

  update(id: string, payload: UpdateClientApplicationRequest): Observable<ApiResult<object | null>> {
    return this.http.put<ApiResult<object | null>>(`${this.apiUrl}/${id}`, payload);
  }

  delete(id: string): Observable<ApiResult<object | null>> {
    return this.http.delete<ApiResult<object | null>>(`${this.apiUrl}/${id}`);
  }
}