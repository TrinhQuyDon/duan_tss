import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../services/notification.service';
export const adminGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const notificationService = inject(NotificationService);
  const allowedRoles: string[] = route.data?.['roles'] || ['admin'];
  const userRole = authService.currentUser()?.role?.toLowerCase()?.trim();
  if (userRole && allowedRoles.includes(userRole)) {
    return true;
  }
  setTimeout(() => {
    notificationService.error('Bạn không có quyền truy cập vào chức năng này!');
  }, 100);
  
  return router.parseUrl('/dashboard');
};
