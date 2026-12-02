import { Injectable, signal, computed } from '@angular/core';
import { AttendanceService } from '../services/attendance.service';
import { AttendanceRecord, AttendanceFormData } from '../models/data.model';
@Injectable({
  providedIn: 'root'
})
export class AttendanceStore {
  private _records = signal<AttendanceRecord[]>([]);
  private _isLoading = signal(false);
  private _error = signal<string | null>(null);
  private _searchQuery = signal('');
  private _filterStatus = signal('all');
  private _selectedMonth = signal(new Date().getMonth() + 1);
  private _selectedYear = signal(new Date().getFullYear());
  readonly records = this._records.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly searchQuery = this._searchQuery.asReadonly();
  readonly filterStatus = this._filterStatus.asReadonly();
  readonly selectedMonth = this._selectedMonth.asReadonly();
  readonly selectedYear = this._selectedYear.asReadonly();
  readonly filteredRecords = computed(() => {
    let result = [...this._records()];
    const query = this._searchQuery().trim().toLowerCase();
    if (query) {
      result = result.filter(r => r.date.toLowerCase().includes(query));
    }
    const status = this._filterStatus();
    if (status !== 'all') {
      result = result.filter(r => r.status === status);
    }
    return result;
  });
  readonly totalDays = computed(() => this._records().length);
  readonly onTimeDays = computed(() =>
    this._records().filter(r => r.status === 'Đúng giờ').length
  );
  readonly lateDays = computed(() =>
    this._records().filter(r => r.status === 'Đi trễ').length
  );
  readonly onTimePercent = computed(() => {
    const total = this.totalDays();
    return total > 0 ? Math.round((this.onTimeDays() / total) * 100) : 0;
  });
  readonly recentRecords = computed(() => this._records().slice(0, 5));
  readonly totalLateMinutes = computed(() =>
    this._records().reduce((sum, r) => sum + (r.lateMinutes || 0), 0)
  );
  readonly totalDeduction = computed(() =>
    this._records().reduce((sum, r) => sum + (r.deductionAmount || 0), 0)
  );
  constructor(private attendanceService: AttendanceService) {}
  loadRecords(): void {
    this._isLoading.set(true);
    this._error.set(null);
    this._records.set([]); 
    this.attendanceService.getAll().subscribe({
      next: (response) => {
        if (response.success && Array.isArray(response.data)) {
          this._records.set(response.data as AttendanceRecord[]);
        }
        this._isLoading.set(false);
      },
      error: (err) => {
        this._error.set('Lỗi khi tải dữ liệu chấm công');
        this._isLoading.set(false);
        this._records.set([]); 
      }
    });
  }
  addRecord(data: AttendanceFormData): Promise<boolean> {
    return new Promise((resolve) => {
      this._isLoading.set(true);
      this.attendanceService.create(data).subscribe({
        next: (response) => {
          if (response.success) {
            this.loadRecords(); 
            resolve(true);
          } else {
            resolve(false);
          }
        },
        error: () => {
          this._isLoading.set(false);
          resolve(false);
        }
      });
    });
  }
  updateRecord(id: number, data: AttendanceFormData): Promise<boolean> {
    return new Promise((resolve) => {
      this._isLoading.set(true);
      this.attendanceService.update(id, data).subscribe({
        next: (response) => {
          if (response.success) {
            this.loadRecords(); 
            resolve(true);
          } else {
            resolve(false);
          }
        },
        error: () => {
          this._isLoading.set(false);
          resolve(false);
        }
      });
    });
  }
  deleteRecord(id: number): Promise<boolean> {
    return new Promise((resolve) => {
      this._isLoading.set(true);
      this.attendanceService.delete(id).subscribe({
        next: (response) => {
          if (response.success) {
            this.loadRecords(); 
            resolve(true);
          } else {
            resolve(false);
          }
        },
        error: () => {
          this._isLoading.set(false);
          resolve(false);
        }
      });
    });
  }
  setSearchQuery(query: string): void {
    this._searchQuery.set(query);
  }
  setFilterStatus(status: string): void {
    this._filterStatus.set(status);
  }
  setMonthYear(month: number, year: number): void {
    this._selectedMonth.set(month);
    this._selectedYear.set(year);
  }
}
