import { NgClass } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthApiService, SupportRequest } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [NgClass, FormsModule],
  templateUrl: './consultation.component.html',
  styleUrl: './consultation.component.css'
})
export class ConsultationsComponent implements OnInit {
  private readonly api = inject(AuthApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  // Danh sách, mục đang chọn và các giá trị lọc/soạn phản hồi trên giao diện.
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

  // Tải yêu cầu khi người dùng mở trang quản lý tư vấn.
  ngOnInit() {
    this.loadRequests();
  }

  // Lọc theo trạng thái và tìm kiếm trên các thông tin khách hàng/yêu cầu.
  get filteredRequests(): SupportRequest[] {
    const query = this.query.trim().toLocaleLowerCase('vi');
    return this.requests.filter(request => {
      const matchesStatus = this.statusFilter === 'all' || request.status === this.statusFilter;
      const searchableText = `${request.name} ${request.email} ${request.phone} ${request.subject} ${request.message}`
        .toLocaleLowerCase('vi');
      return matchesStatus && (!query || searchableText.includes(query));
    });
  }

  // Tải lại danh sách, giữ mục đang chọn nếu mục đó vẫn còn tồn tại.
  loadRequests() {
    this.loading = true;
    this.errorMessage = '';
    this.changeDetector.markForCheck();
    this.api.getRequests().subscribe({
      next: requests => {
        const selectedId = this.selected?.id;
        this.requests = requests;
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

  // Chọn một yêu cầu và đồng bộ nội dung phản hồi/trạng thái vào form.
  selectRequest(request: SupportRequest) {
    this.selected = request;
    this.saveMessage = '';
    this.syncDrafts();
  }

  // Chỉ chấp nhận hai trạng thái hợp lệ; các giá trị khác hiển thị tất cả.
  setStatusFilter(value: string) {
    this.statusFilter = value === 'pending' || value === 'replied' ? value : 'all';
  }

  // Chuyển mã trạng thái API thành nhãn và màu hiển thị.
  displayStatus(status: string): string {
    return status === 'replied' ? 'Đã chốt' : 'Chưa tư vấn';
  }

  statusClass(status: string): string {
    return status === 'replied' ? 'status-potential' : 'status-new';
  }

  // Định dạng ngày hợp lệ theo locale Việt Nam, giữ nguyên nếu không parse được.
  dateLabel(value: string): string {
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }

  // Gửi phản hồi/trạng thái lên API và chỉ cập nhật giao diện khi lưu thành công.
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

  // Khởi tạo nội dung form từ yêu cầu đang chọn hoặc giá trị mặc định.
  private syncDrafts() {
    this.statusDraft = this.selected?.status === 'replied' ? 'replied' : 'pending';
    this.replyDraft = this.selected?.reply ?? '';
  }
}
