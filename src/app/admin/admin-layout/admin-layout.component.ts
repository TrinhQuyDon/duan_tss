import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthApiService } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.css'
})
export class AdminLayoutComponent implements OnInit {
  // Lấy thông tin phiên đăng nhập và điều hướng khi phiên không còn hợp lệ.
  private readonly auth = inject(AuthApiService);
  private readonly router = inject(Router);
  private readonly changeDetector = inject(ChangeDetectorRef);

  // Tải vai trò để giới hạn mục điều hướng quản lý nhân viên.
  ngOnInit() {
    this.auth.currentSession().subscribe({
      next: () => { this.changeDetector.markForCheck(); },
      error: () => { void this.router.navigateByUrl('/login'); }
    });
  }

  // Tiêu đề thay đổi theo trang con đang mở trong khu vực quản trị.
  get pageTitle(): string {
    const path = location.pathname;
    if (path.includes('employees')) return 'Quản lý nhân viên';
    return 'Quản lý yêu cầu tư vấn';
  }

  // Kết thúc phiên phía backend rồi đưa người dùng về màn hình đăng nhập.
  logout() {
    this.auth.logout().subscribe({
      next: () => { void this.router.navigateByUrl('/login'); },
      error: () => { void this.router.navigateByUrl('/login'); }
    });
  }
}
