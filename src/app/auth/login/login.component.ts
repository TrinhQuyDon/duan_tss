import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthApiService } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private readonly auth = inject(AuthApiService);
  private readonly router = inject(Router);
  private readonly changeDetector = inject(ChangeDetectorRef);
  username = '';
  password = '';
  message = '';
  busy = false;

  submit() {
    this.busy = true;
    this.message = '';
    this.auth.login({ username: this.username, password: this.password }).subscribe({
      next: result => {
        this.busy = false;
        this.changeDetector.markForCheck();
        void this.router.navigateByUrl(result.redirectTo);
      },
      error: error => {
        this.busy = false;
        // Show a specific message when Flask is unavailable.
        this.message = error?.status === 0
          ? 'Không kết nối được Flask tại cổng 5000. Hãy chạy npm run backend trong thư mục CRM_PROJECT.'
          : error?.error?.message ?? 'Không đăng nhập được. Kiểm tra Flask và kết nối SQL Server.';
        this.changeDetector.markForCheck();
      }
    });
  }
}
