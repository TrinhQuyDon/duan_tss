import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthApiService } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './employee-layout.component.html',
  styleUrl: './employee-layout.component.css'
})
export class EmployeeLayoutComponent {
  private readonly auth = inject(AuthApiService);
  private readonly router = inject(Router);

  get pageTitle(): string {
    return location.pathname.includes('customers') ? 'Quản lý khách hàng' : 'Dashboard tổng kết';
  }

  logout() {
    this.auth.logout().subscribe({
      next: () => { void this.router.navigateByUrl('/login'); },
      error: () => { void this.router.navigateByUrl('/login'); }
    });
  }
}
