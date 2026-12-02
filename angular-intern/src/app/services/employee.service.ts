import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, EmployeeInfo, Department } from '../models/data.model';
@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  private apiUrl = 'http://localhost:5188/api/employees';
  constructor(private http: HttpClient) { }
  getAll(date?: string): Observable<ApiResponse<EmployeeInfo[]>> {
    const url = date ? `${this.apiUrl}?date=${date}` : this.apiUrl;
    return this.http.get<ApiResponse<EmployeeInfo[]>>(url);
  }
  getPaged(page: number, pageSize: number, search: string = '', departmentId: string = ''): Observable<ApiResponse<any>> {
    let url = `${this.apiUrl}/paged?page=${page}&pageSize=${pageSize}`;
    if (search) url += `&search=${encodeURIComponent(search)}`;
    if (departmentId) url += `&departmentId=${departmentId}`;
    return this.http.get<ApiResponse<any>>(url);
  }
  getById(id: number): Observable<ApiResponse<EmployeeInfo>> {
    return this.http.get<ApiResponse<EmployeeInfo>>(`${this.apiUrl}/${id}`);
  }
  create(data: any): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(this.apiUrl, data);
  }
  update(id: number, data: any): Observable<ApiResponse<any>> {
    return this.http.put<ApiResponse<any>>(`${this.apiUrl}/${id}`, data);
  }
  delete(id: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`);
  }
  getDepartments(): Observable<ApiResponse<Department[]>> {
    return this.http.get<ApiResponse<Department[]>>('http://localhost:5188/api/departments');
  }
}
