import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';

export interface MyProfile {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  address?: string | null;
  userTypeName?: string | null;
  isActive: boolean;
  tenantName?: string | null;
  roles: string[];
  createdDate: string;
  modifiedDate?: string | null;
}

export interface UpdateMyProfileRequest {
  firstName: string;
  lastName: string;
  phoneNumber: string;
  address?: string | null;
}

export interface ChangeMyPasswordRequest {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
}

/** The logged-in user's own profile; the server takes the user from the login token. */
@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly apiUrl = '/Profile';

  constructor(private readonly http: HttpClient) {}

  getMyProfile(): Observable<ApiResponse<MyProfile>> {
    return this.http.get<ApiResponse<MyProfile>>(`${this.apiUrl}/me`);
  }

  updateMyProfile(payload: UpdateMyProfileRequest): Observable<ApiResponse<MyProfile>> {
    return this.http.put<ApiResponse<MyProfile>>(`${this.apiUrl}/update-me`, payload);
  }

  changeMyPassword(payload: ChangeMyPasswordRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/change-password`, payload);
  }
}
