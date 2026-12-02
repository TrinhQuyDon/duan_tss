import { Injectable, signal, computed, effect } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, catchError, throwError } from 'rxjs';
export interface UserInfo {
  employeeId: number;
  employeeCode: string;
  fullName: string;
  email: string;
  departmentName: string;
  positionName: string;
  role: string;
  avatar: string | null;
}
export interface LoginResponse {
  success: boolean;
  message: string;
  data: {
    token: string;
    refreshToken?: string;
    user: UserInfo;
  };
}
@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly apiUrl = 'http://localhost:5188/api/auth';
  private readonly TOKEN_KEY = 'auth_token';
  private readonly REFRESH_TOKEN_KEY = 'refresh_token';
  private readonly USER_KEY = 'user_info';
  private _currentUser = signal<UserInfo | null>(this.loadUserFromStorage());
  isLoggedIn = computed(() => this._currentUser() !== null && !!this.getToken());
  currentUser = this._currentUser.asReadonly();
  isAdmin = computed(() => this._currentUser()?.role?.toLowerCase()?.trim() === 'admin');
  isManager = computed(() => this._currentUser()?.role?.toLowerCase()?.trim() === 'manager');
  isManagerOrAdmin = computed(() => {
    const role = this._currentUser()?.role?.toLowerCase()?.trim();
    return role === 'admin' || role === 'manager';
  });
  hasRole(role: string): boolean {
    return this._currentUser()?.role?.toLowerCase()?.trim() === role.toLowerCase().trim();
  }
  displayName = computed(() => {
    const user = this._currentUser();
    if (!user) return '';
    const parts = user.fullName.trim().split(' ');
    return parts[parts.length - 1];
  });
  userPosition = computed(() => {
    const user = this._currentUser();
    if (!user) return '';
    return `${user.departmentName} - ${user.positionName}`;
  });
  constructor(private http: HttpClient, private router: Router) {
    effect(() => {
      const user = this._currentUser();
      if (user) {
        localStorage.setItem(this.USER_KEY, JSON.stringify(user));
      } else {
        localStorage.removeItem(this.USER_KEY);
      }
    });
  }
  login(username: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, { username, password }).pipe(
      tap(response => {
        if (response.success && response.data) {
          localStorage.setItem(this.TOKEN_KEY, response.data.token);
          if (response.data.refreshToken) {
            localStorage.setItem(this.REFRESH_TOKEN_KEY, response.data.refreshToken);
          }
          this._currentUser.set(response.data.user);
        }
      }),
      catchError(error => {
        return throwError(() => error);
      })
    );
  }
  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.REFRESH_TOKEN_KEY);
    this._currentUser.set(null);
    window.location.href = '/login';
  }
  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }
  getRefreshToken(): string | null {
    return localStorage.getItem(this.REFRESH_TOKEN_KEY);
  }
  refreshTokenApi(): Observable<any> {
    const refreshToken = this.getRefreshToken();
    if (!refreshToken) return throwError(() => new Error("No refresh token"));
    return this.http.post<any>(`${this.apiUrl}/refresh-token`, { refreshToken }).pipe(
      tap(res => {
        if (res.success && res.data) {
          localStorage.setItem(this.TOKEN_KEY, res.data.token);
          localStorage.setItem(this.REFRESH_TOKEN_KEY, res.data.refreshToken);
        }
      })
    );
  }
  private loadUserFromStorage(): UserInfo | null {
    try {
      const raw = localStorage.getItem(this.USER_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }
  changePassword(oldPassword: string, newPassword: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/change-password`, { oldPassword, newPassword });
  }
}
