import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthApiService } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  private readonly auth = inject(AuthApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  accountMenuOpen = false;
  isAuthenticated = false;
  sessionChecked = false;
  loggingOut = false;
  logoutMessage = '';

  get consultationRoute(): string | null {
    if (!this.sessionChecked) return null;
    return this.isAuthenticated ? '/register' : '/login';
  }

  // The session controls both consultation navigation and account-menu actions.
  ngOnInit() {
    this.auth.currentSession().subscribe({
      next: () => {
        this.isAuthenticated = true;
        this.sessionChecked = true;
        this.changeDetector.markForCheck();
      },
      error: () => {
        this.isAuthenticated = false;
        this.sessionChecked = true;
        this.changeDetector.markForCheck();
      }
    });
  }

  toggleAccountMenu() {
    this.accountMenuOpen = !this.accountMenuOpen;
  }

  closeAccountMenu() {
    this.accountMenuOpen = false;
  }

  logout() {
    if (this.loggingOut) return;
    this.loggingOut = true;
    this.logoutMessage = '';
    this.auth.logout().subscribe({
      next: () => {
        this.loggingOut = false;
        this.isAuthenticated = false;
        this.closeAccountMenu();
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.loggingOut = false;
        this.logoutMessage = error?.error?.message ?? 'Không đăng xuất được. Vui lòng thử lại.';
        this.changeDetector.markForCheck();
      }
    });
  }
}
