import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../services/notification.service';
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const notificationService = inject(NotificationService);
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const isLoginRequest = req.url.includes('/api/auth/login');
      switch (error.status) {
        case 0:
          if (!isLoginRequest) {
            notificationService.error('❌ Không thể kết nối đến máy chủ. Vui lòng kiểm tra lại!');
          }
          break;
        case 400:
          if (!isLoginRequest) {
            const msg = error.error?.message ?? 'Dữ liệu không hợp lệ.';
            notificationService.error(`❌ ${msg}`);
          }
          break;
        case 401:
          notificationService.warning('⚠️ Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.');
          authService.logout();
          break;
        case 403:
          notificationService.error('🚫 Bạn không có quyền thực hiện thao tác này.');
          break;
        case 404:
          if (!isLoginRequest) {
            notificationService.error('🔍 Không tìm thấy dữ liệu yêu cầu.');
          }
          break;
        case 500:
        case 502:
        case 503:
          notificationService.error('🔥 Lỗi máy chủ. Vui lòng thử lại sau.');
          break;
        default:
          if (!isLoginRequest && error.status > 0) {
            notificationService.error(`❌ Đã xảy ra lỗi (${error.status}). Vui lòng thử lại.`);
          }
      }
      return throwError(() => error);
    })
  );
};
