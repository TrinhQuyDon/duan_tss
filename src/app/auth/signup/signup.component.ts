import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthApiService } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './signup.component.html',
  styleUrl: './signup.component.css'
})
export class SignupComponent {
  private readonly auth = inject(AuthApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  name = '';
  username = '';
  email = '';
  phone = '';
  password = '';
  passwordConfirm = '';
  busy = false;
  success = false;
  message = '';

  submit() {
    this.success = false;
    this.message = '';
    // Reject mismatched passwords before sending the request.
    if (this.password !== this.passwordConfirm) {
      this.message = 'Mật khẩu nhập lại chưa khớp.';
      return;
    }
    this.busy = true;
    this.auth.register({
      name: this.name,
      username: this.username,
      email: this.email,
      phone: this.phone,
      password: this.password
    }).subscribe({
      next: () => {
        this.busy = false;
        this.success = true;
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.busy = false;
        this.message = error?.error?.message ?? 'Không đăng ký được tài khoản trong SQL Server.';
        this.changeDetector.markForCheck();
      }
    });
  }
}
