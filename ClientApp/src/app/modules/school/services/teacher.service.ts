import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../core/models/api-response';

export interface Teacher {
  id?: string;
  name: string;
  contactNumber: string;
  address?: string;
  isActive: boolean;
}

export interface TeacherList {
  items: Teacher[];
  totalRecord: number;
  page: number;
  pageSize: number;
}

@Injectable({
  providedIn: 'root'
})
export class TeacherService {
  private http = inject(HttpClient);
  private apiUrl = '/Teacher';

  getTeachers(): Observable<ApiResponse<TeacherList>> {
    return this.http.post<ApiResponse<TeacherList>>(`${this.apiUrl}/get-teacher-list`, {});
  }

  getTeacher(id: string): Observable<ApiResponse<Teacher>> {
    return this.http.get<ApiResponse<Teacher>>(`${this.apiUrl}/${id}`);
  }

  createTeacher(teacher: Teacher): Observable<ApiResponse<Teacher>> {
    return this.http.post<ApiResponse<Teacher>>(`${this.apiUrl}/save-teacher`, teacher);
  }

  updateTeacher(teacher: Teacher): Observable<ApiResponse<Teacher>> {
    return this.http.put<ApiResponse<Teacher>>(`${this.apiUrl}/update-teacher`, teacher);
  }

  deleteTeacher(id: string): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.apiUrl}/delete-teacher/${id}`);
  }

  getTeacherDropdown(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/get-teacher-dropdown`);
  }
}
