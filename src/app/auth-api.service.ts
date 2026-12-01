import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

// API response shapes shared by the standalone pages.
export interface AuthSession {
  name: string;
  role: UserRole;
  email?: string;
  phone?: string;
}

export type UserRole = 'Khách hàng' | 'Nhân viên' | 'Quản trị viên';

export interface SupportSettings {
  supportEmail: string;
}

export interface SupportRequest {
  id: number;
  name: string;
  phone: string;
  email: string;
  subject: string;
  message: string;
  reply: string;
  createdAt: string;
  status: 'pending' | 'replied';
  assignedTo: string;
}

export interface EmployeeAccount {
  id: number;
  name: string;
  username: string;
  email: string;
  phone: string;
  role: UserRole;
}

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private readonly http = inject(HttpClient);

  // Keep frontend requests pointed at the Flask API through the development proxy.
  register(data: { name: string; username: string; email: string; phone: string; password: string }) {
    return this.http.post<{ ok: boolean; id: number; message: string }>('/api/support/register', data);
  }

  login(data: { username: string; password: string }) {
    return this.http.post<{ ok: boolean; name: string; role: UserRole; redirectTo: string }>('/api/support/login', data);
  }

  currentSession(): Observable<AuthSession> {
    return this.http.get<AuthSession>('/api/support/session');
  }

  logout() {
    return this.http.post<{ ok: boolean }>('/api/support/logout', {});
  }

  getSettings() {
    return this.http.get<SupportSettings>('/api/support/settings');
  }

  createRequest(data: { name: string; phone: string; subject: string; message: string }) {
    return this.http.post<{ ok: boolean; id: number; createdAt: string; message: string }>('/api/support/requests', data);
  }

  getRequests() {
    return this.http.get<SupportRequest[]>('/api/support/requests');
  }

  updateRequest(id: number, data: { reply: string; status: 'pending' | 'replied' }) {
    return this.http.put<{ ok: boolean }>(`/api/support/requests/${id}`, data);
  }

  getEmployees(): Observable<EmployeeAccount[]> {
    return this.http.get<EmployeeAccount[]>('/api/support/employees');
  }

  createEmployee(data: { name: string; username: string; email: string; phone: string; password: string }) {
    return this.http.post<{ ok: boolean; id: number }>('/api/support/employees', data);
  }

  updateEmployee(id: number, data: { name: string; username: string; email: string; phone: string; password?: string }) {
    return this.http.put<{ ok: boolean }>(`/api/support/employees/${id}`, data);
  }

  deleteEmployee(id: number) {
    return this.http.delete<{ ok: boolean }>(`/api/support/employees/${id}`);
  }
}
