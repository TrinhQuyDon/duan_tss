import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { AuthApiService, UserRole } from '../auth-api.service';

function homeForRole(role: UserRole): string {
  if (role === 'Quản trị viên') return '/admin/consultations';
  if (role === 'Nhân viên') return '/employee/dashboard';
  return '/';
}

export function roleGuard(requiredRole: UserRole): CanActivateFn {
  return () => {
    const api = inject(AuthApiService);
    const router = inject(Router);
    return api.currentSession().pipe(
      map(user => user.role === requiredRole ? true : router.parseUrl(homeForRole(user.role))),
      catchError(() => of(router.parseUrl('/login')))
    );
  };
}
