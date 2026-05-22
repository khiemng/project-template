import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, switchMap } from 'rxjs';
import { environment } from '../../environments/environment';
import { SharedHttpService } from '../shared/services/shared-http.service';
import { UpdateProfileRequest } from '../models/user-profile-request';
import { UserProfileDto } from '../models/user-profile-dto';
import { UserDto } from '../models/user-dto';
import { CreateUpdateUserRequest } from '../models/create-update-user-request';
import { ApiResult } from '../models/api-result';
import { UserDetailsResponse } from '../models/user-details-response';

@Injectable({ providedIn: 'root' })
export class UserService {
  private apiUrl = `${environment.apiBaseUrl}/users`;
  private readonly fileBaseUrl =
    ((environment as { fileBaseUrl?: string; apiBaseUrl: string }).fileBaseUrl ?? environment.apiBaseUrl).replace(/\/+$/, '');

  private http = inject(HttpClient);
  private sharedHttp = inject(SharedHttpService);

  getAll(): Observable<ApiResult<UserDto[]>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers => this.http.get<ApiResult<UserDto[]>>(this.apiUrl, { headers }))
    );
  }

  getById(id: string): Observable<ApiResult<UserDto>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers => this.http.get<ApiResult<UserDto>>(`${this.apiUrl}/${id}`, { headers }))
    );
  }

  create(user: CreateUpdateUserRequest): Observable<ApiResult<string>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.post<ApiResult<string>>(`${this.apiUrl}/create-without-password`, user, { headers })
      )
    );
  }

  update(id: string, user: CreateUpdateUserRequest): Observable<ApiResult<void>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.put<ApiResult<void>>(`${this.apiUrl}/${id}`, user, { headers })
      )
    );
  }

  updateProfile(req: UpdateProfileRequest): Observable<ApiResult<string>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.put<ApiResult<string>>(`${this.apiUrl}/${req.id}/profile`, req, { headers })
      )
    );
  }

  delete(id: string): Observable<ApiResult<void>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.delete<ApiResult<void>>(`${this.apiUrl}/${id}`, { headers })
      )
    );
  }

  deleteAvatar(userId: string): Observable<ApiResult<UserProfileDto>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.delete<ApiResult<UserProfileDto>>(`${this.apiUrl}/${userId}/avatar`, { headers })
      )
    );
  }

  getCurrentProfile(userId: string): Observable<ApiResult<UserProfileDto>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.get<ApiResult<UserProfileDto>>(`${this.apiUrl}/${userId}/profile`, { headers })
      )
    );
  }

  uploadAvatar(userId: string, file: File): Observable<ApiResult<{ avatarUrl: string }>> {
    const formData = new FormData();
    formData.append('file', file);
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.post<ApiResult<{ avatarUrl: string }>>(`${this.apiUrl}/${userId}/avatar`, formData, { headers })
      )
    );
  }

  changePassword(userId: string, currentPassword: string, newPassword: string): Observable<ApiResult<string>> {
    const payload = { userId, currentPassword, newPassword };
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers =>
        this.http.post<ApiResult<string>>(`${this.apiUrl}/${userId}/change-password`, payload, { headers })
      )
    );
  }

  getUserDetails(id: string): Observable<ApiResult<UserDetailsResponse>> {
    return this.sharedHttp.authHeaders$().pipe(
      switchMap(headers => {
        return this.http.get<ApiResult<UserDetailsResponse>>(`${this.apiUrl}/${id}/details`, { headers });
      })
    );
  }
}