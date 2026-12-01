import { NgClass } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthApiService, SupportRequest } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [NgClass, FormsModule],
  templateUrl: './customer.component.html',
  styleUrl: './customer.component.css'
})
export class CustomersComponent implements OnInit {
  private readonly api = inject(AuthApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  requests: SupportRequest[] = [];
  selected: SupportRequest | null = null;
  query = '';
  statusFilter: 'all' | 'pending' | 'replied' = 'all';
  statusDraft: 'pending' | 'replied' = 'pending';
  replyDraft = '';
  loading = true;
  saving = false;
  errorMessage = '';
  saveMessage = '';

  ngOnInit() {
    this.loadRequests();
  }

  // Search and status filtering run on the already-loaded request list.
  get filteredRequests(): SupportRequest[] {
    const query = this.query.trim().toLocaleLowerCase('vi');
    return this.requests.filter(request => {
      const matchesStatus = this.statusFilter === 'all' || request.status === this.statusFilter;
      const searchableText = `${request.name} ${request.email} ${request.phone} ${request.subject} ${request.message}`
        .toLocaleLowerCase('vi');
      return matchesStatus && (!query || searchableText.includes(query));
    });
  }

  loadRequests() {
    this.loading = true;
    this.errorMessage = '';
    this.changeDetector.markForCheck();
    this.api.getRequests().subscribe({
      next: requests => {
        const selectedId = this.selected?.id;
        this.requests = requests;
        // Keep the current selection when refreshing, otherwise select the first row.
        this.selected = requests.find(request => request.id === selectedId) ?? requests[0] ?? null;
        this.syncDrafts();
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.errorMessage = error?.error?.message ?? 'Không tải được danh sách yêu cầu.';
        this.loading = false;
        this.changeDetector.markForCheck();
      }
    });
  }

  selectRequest(request: SupportRequest) {
    this.selected = request;
    this.saveMessage = '';
    this.syncDrafts();
  }

  setStatusFilter(value: string) {
    this.statusFilter = value === 'pending' || value === 'replied' ? value : 'all';
  }

  displayStatus(status: string): string {
    return status === 'replied' ? 'Đã chốt' : 'Chưa tư vấn';
  }

  statusClass(status: string): string {
    return status === 'replied' ? 'status-potential' : 'status-new';
  }

  dateLabel(value: string): string {
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }

  saveRequest() {
    const selected = this.selected;
    if (!selected || this.saving) return;
    this.saving = true;
    this.errorMessage = '';
    this.saveMessage = '';
    this.api.updateRequest(selected.id, { reply: this.replyDraft, status: this.statusDraft }).subscribe({
      next: () => {
        selected.reply = this.replyDraft.trim();
        selected.status = this.statusDraft;
        this.saving = false;
        this.saveMessage = 'Đã lưu phản hồi và trạng thái vào SQL Server.';
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.saving = false;
        this.errorMessage = error?.error?.message ?? 'Không lưu được thay đổi vào SQL Server.';
        this.changeDetector.markForCheck();
      }
    });
  }

  private syncDrafts() {
    this.statusDraft = this.selected?.status === 'replied' ? 'replied' : 'pending';
    this.replyDraft = this.selected?.reply ?? '';
  }
}
