import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { timeout } from 'rxjs';
import { AuthApiService } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent implements OnInit {
  private readonly api = inject(AuthApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  name = '';
  email = '';
  phone = '';
  need = '';
  consent = false;
  busy = false;
  submitted = false;
  message = '';
  supportEmail = '';

  ngOnInit() {
    this.api.getSettings().subscribe({
      next: settings => { this.supportEmail = settings.supportEmail; },
      error: () => { this.supportEmail = ''; }
    });
    this.api.currentSession().subscribe({
      next: user => {
        this.name = user.name;
        this.email = user.email ?? '';
        this.phone = user.phone ?? '';
      },
      error: error => {
        this.message = error?.error?.message ?? 'Không tải được thông tin tài khoản.';
      }
    });
  }

  // Bound the request so an unresponsive backend cannot leave the form disabled.
  submit() {
    if (this.busy) return;
    this.submitted = false;
    this.message = '';
    this.busy = true;
    const request = this.api.createRequest({
      name: this.name,
      phone: this.phone,
      subject: 'Đăng ký tư vấn',
      message: this.need
    });
    request.pipe(timeout({ first: 10000 })).subscribe({
      next: () => {
        this.busy = false;
        this.submitted = true;
        this.need = '';
        this.consent = false;
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.busy = false;
        this.message = error?.name === 'TimeoutError'
          ? 'Máy chủ chưa phản hồi. Yêu cầu có thể đã được lưu; hãy kiểm tra danh sách trước khi gửi lại.'
          : error?.error?.message ?? 'Gửi yêu cầu thất bại. Vui lòng thử lại.';
        this.changeDetector.markForCheck();
      }
    });
  }
}
