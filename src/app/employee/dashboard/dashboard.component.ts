import { DatePipe } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { AuthApiService, SupportRequest } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [DatePipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(AuthApiService);
  requests: SupportRequest[] = [];
  loading = true;
  errorMessage = '';
  total = 0;
  pending = 0;
  replied = 0;
  updatedAt = new Date().toLocaleDateString('vi-VN');
  daily: { label: string; count: number; height: number }[] = [];

  ngOnInit() {
    this.api.getRequests().subscribe({
      next: requests => {
        this.requests = requests;
        this.total = requests.length;
        this.pending = requests.filter(request => request.status === 'pending').length;
        this.replied = requests.filter(request => request.status === 'replied').length;
        this.buildDailyCounts(requests);
        this.loading = false;
      },
      error: error => {
        this.errorMessage = error?.error?.message ?? 'Không tải được yêu cầu từ máy chủ.';
        this.loading = false;
      }
    });
  }

  get recentRequests(): SupportRequest[] {
    return [...this.requests].sort((a, b) => b.createdAt.localeCompare(a.createdAt)).slice(0, 5);
  }

  // Keep the chart limited to the seven most recent calendar days.
  private buildDailyCounts(requests: SupportRequest[]) {
    const days: { key: string; label: string }[] = [];
    const today = new Date();
    for (let offset = 6; offset >= 0; offset--) {
      const date = new Date(today);
      date.setDate(today.getDate() - offset);
      const key = `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
      days.push({ key, label: date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit' }) });
    }
    const counts = days.map(day => requests.filter(request => request.createdAt.slice(0, 10) === day.key).length);
    const max = Math.max(1, ...counts);
    this.daily = days.map((day, index) => ({ label: day.label, count: counts[index], height: Math.max(3, counts[index] / max * 100) }));
  }
}
