import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, AttendanceRecord, AttendanceFormData, AttendanceApiResponse, MonthlyDeductionSummary } from '../models/data.model';
import { AuthService } from './auth.service';
@Injectable({
  providedIn: 'root'
})
export class AttendanceService {
  private apiUrl = 'http://localhost:5188/api/attendance';
  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) { }
  private getEmployeeId(): number {
    return this.authService.currentUser()?.employeeId ?? 0;
  }
  getAll(): Observable<AttendanceApiResponse> {
    const params = new HttpParams().set('employeeId', this.getEmployeeId().toString());
    return this.http.get<AttendanceApiResponse>(this.apiUrl, { params });
  }
  getByEmployee(employeeId: number): Observable<ApiResponse<AttendanceRecord[]>> {
    const params = new HttpParams().set('employeeId', employeeId.toString());
    return this.http.get<ApiResponse<AttendanceRecord[]>>(this.apiUrl, { params });
  }
  create(data: AttendanceFormData): Observable<AttendanceApiResponse> {
    const requestData = {
      employeeId: data.employeeId || this.getEmployeeId(),
      workDate: data.workDate || data.date || '',
      checkInTime: data.checkInTime || data.checkIn || '',
      checkOutTime: data.checkOutTime || data.checkOut || null,
      status: data.status || 'Đang làm việc',
      lateMinutes: data.lateMinutes || 0,
      earlyLeaveMinutes: data.earlyLeaveMinutes || 0,
      deductionAmount: data.deductionAmount || 0,
      note: data.note || ''
    };
    return this.http.post<AttendanceApiResponse>(this.apiUrl, requestData);
  }
  update(id: number, data: AttendanceFormData): Observable<AttendanceApiResponse> {
    const requestData = {
      employeeId: data.employeeId || this.getEmployeeId(),
      workDate: data.workDate || data.date || '',
      checkInTime: data.checkInTime || data.checkIn || '',
      checkOutTime: data.checkOutTime || data.checkOut || null,
      status: data.status || '',
      lateMinutes: data.lateMinutes || 0,
      earlyLeaveMinutes: data.earlyLeaveMinutes || 0,
      deductionAmount: data.deductionAmount || 0,
      note: data.note || ''
    };
    return this.http.put<AttendanceApiResponse>(`${this.apiUrl}/${id}`, requestData);
  }
  delete(id: number): Observable<AttendanceApiResponse> {
    return this.http.delete<AttendanceApiResponse>(`${this.apiUrl}/${id}`);
  }
  getMonthlyDeductions(employeeId: number, month: number, year: number): Observable<ApiResponse<MonthlyDeductionSummary>> {
    const params = new HttpParams()
      .set('employeeId', employeeId.toString())
      .set('month', month.toString())
      .set('year', year.toString());
    return this.http.get<ApiResponse<MonthlyDeductionSummary>>(`${this.apiUrl}/deductions`, { params });
  }
}
