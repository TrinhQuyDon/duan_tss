import { Component, OnInit, OnDestroy, computed, signal } from '@angular/core';
import { AttendanceStore } from './stores/attendance.store';
import { NotificationService } from './services/notification.service';
import { AuthService } from './services/auth.service';
import { AttendanceRecord } from './models/data.model';
import { EmployeeService } from './services/employee.service';
const SUNDAY = 0;
const SATURDAY = 6;
const WORK_START_HOUR = 8;
const WORK_START_MINUTE = 0;
const WORK_END_HOUR = 17;
const WORK_END_MINUTE = 30;
const WORK_START_IN_MINUTES = WORK_START_HOUR * 60 + WORK_START_MINUTE;
const WORK_END_IN_MINUTES = WORK_END_HOUR * 60 + WORK_END_MINUTE;
@Component({
  selector: 'app-dashboard',
  standalone: true,
  styleUrls: ['./app.css'],
  template: `
    @if (isAdmin()) {
      <!-- GIAO DIỆN DÀNH CHO ADMIN -->
      <div class="admin-dashboard-container">
        <div class="welcome-banner" style="background: linear-gradient(135deg, var(--primary), #5c4dff); color: white; padding: 2rem; border-radius: 12px; margin-bottom: 2rem;">
          <h2>Dashboard Dành Cho Ban Quản Trị</h2>
          <p>Xin chào {{ authService.currentUser()?.fullName }}, chúc bạn một ngày làm việc hiệu quả!</p>
        </div>
        <div class="stats-grid">
          <div class="stat-card primary">
            <div class="stat-card-header">
              <div class="stat-icon primary"><span class="material-icons-round">people</span></div>
              <span class="stat-label">Tổng Nhân Sự</span>
            </div>
            <div class="stat-value">{{ totalEmployees() }}</div>
            <div class="stat-desc">Đang làm việc tại công ty</div>
          </div>
          <div class="stat-card success">
            <div class="stat-card-header">
              <div class="stat-icon success"><span class="material-icons-round">how_to_reg</span></div>
              <span class="stat-label">Có Mặt Hôm Nay</span>
            </div>
            <div class="stat-value">{{ presentEmployees() }}</div>
            <div class="stat-desc">Nhân viên đã chấm công</div>
          </div>
          <div class="stat-card warning">
            <div class="stat-card-header">
              <div class="stat-icon warning" style="color: #ed6c02; background: #fff4e5;"><span class="material-icons-round">directions_run</span></div>
              <span class="stat-label">Nghỉ phép</span>
            </div>
            <div class="stat-value">{{ absentEmployees() }}</div>
            <div class="stat-desc">Vắng</div>
          </div>
        </div>
      </div>
    } @else {
      <!-- GIAO DIỆN DÀNH CHO NHÂN VIÊN -->
      <!-- Quick Check-in Card -->
      <div class="checkin-card">
        <div class="checkin-content">
          <div class="checkin-info">
            <h3>{{ greeting() }}</h3>
            <div class="checkin-time">{{ currentTime }}</div>
            <div class="checkin-date">{{ currentDate }}</div>
          </div>
          <button class="btn-checkin-large" (click)="quickCheckIn()">
            <span class="material-icons-round">login</span>
            Chấm công ngay
          </button>
        </div>
      </div>
      <!-- Stats Grid — Dùng computed signals từ AttendanceStore -->
      <div class="stats-grid">
        <div class="stat-card primary">
          <div class="stat-card-header">
            <div class="stat-icon primary">
              <span class="material-icons-round">calendar_month</span>
            </div>
            <span class="stat-label">Tổng cộng</span>
          </div>
          <div class="stat-value">{{ store.totalDays() }}</div>
          <div class="stat-desc">Ngày công đã ghi nhận</div>
        </div>
        <div class="stat-card success">
          <div class="stat-card-header">
            <div class="stat-icon success">
              <span class="material-icons-round">check_circle</span>
            </div>
            <span class="stat-label">Đúng giờ</span>
          </div>
          <div class="stat-value">{{ store.onTimeDays() }}</div>
          <div class="stat-desc">Ngày đi đúng giờ</div>
        </div>
        <div class="stat-card danger">
          <div class="stat-card-header">
            <div class="stat-icon danger">
              <span class="material-icons-round">warning</span>
            </div>
            <span class="stat-label">Đi trễ</span>
          </div>
          <div class="stat-value">{{ store.lateDays() }}</div>
          <div class="stat-desc">Ngày đi trễ</div>
        </div>
        <div class="stat-card info">
          <div class="stat-card-header">
            <div class="stat-icon info">
              <span class="material-icons-round">percent</span>
            </div>
            <span class="stat-label">Tỷ lệ</span>
          </div>
          <div class="stat-value">{{ store.onTimePercent() }}%</div>
          <div class="stat-desc">Tỷ lệ đúng giờ</div>
        </div>
      </div>
      <!-- Recent Records — Dùng recentRecords từ store -->
      <div class="section-card">
        <div class="section-header">
          <div class="section-title">
            <span class="material-icons-round">schedule</span>
            Chấm công gần đây
          </div>
        </div>
        @if (store.isLoading()) {
          <div class="loading-container">
            <div class="loading-spinner"></div>
            <p>Đang tải dữ liệu...</p>
          </div>
        } @else if (store.recentRecords().length === 0) {
          <div class="empty-state">
            <span class="material-icons-round">event_busy</span>
            <p>Chưa có dữ liệu chấm công</p>
            <small>Hãy bắt đầu chấm công ngày hôm nay!</small>
          </div>
        } @else {
          <div class="table-wrapper">
            <table class="data-table">
              <thead>
                <tr>
                  <th>STT</th>
                  <th>Ngày</th>
                  <th>Giờ vào</th>
                  <th>Giờ ra</th>
                  <th>Trạng thái</th>
                </tr>
              </thead>
              <tbody>
                @for (record of store.recentRecords(); track record.id; let i = $index) {
                  <tr>
                    <td class="td-index">{{ i + 1 }}</td>
                    <td class="td-date">{{ record.date }}</td>
                    <td>
                      <div class="td-time">
                        <span class="material-icons-round">login</span>
                        {{ record.checkIn }}
                      </div>
                    </td>
                    <td>
                      <div class="td-time">
                        <span class="material-icons-round">logout</span>
                        {{ record.checkOut }}
                      </div>
                    </td>
                    <td>
                      @switch (record.status) {
                        @case ('Đúng giờ') { <span class="status-badge done">Đúng giờ</span> }
                        @case ('Đi trễ') { <span class="status-badge todo">Đi trễ</span> }
                        @case ('Về sớm') { <span class="status-badge warning">Về sớm</span> }
                        @case ('Cảnh báo') { <span class="status-badge warning">Cảnh báo</span> }
                        @case ('Đang làm việc') { <span class="status-badge doing" style="background: var(--info-bg); color: var(--info);">Đang làm việc</span> }
                        @default { <span class="status-badge">{{ record.status }}</span> }
                      }
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        }
      </div>
    }
  `
})
export class DashboardComponent implements OnInit, OnDestroy {
  currentTime = '';
  currentDate = '';
  isAdmin = computed(() => this.authService.isAdmin());
  private timerInterval: any;
  greeting = computed(() => {
    const hour = new Date().getHours();
    if (hour < 12) return 'Xin chào, chào buổi sáng!';
    if (hour < 18) return 'Xin chào, chào buổi chiều!';
    return 'Xin chào, chào buổi tối!';
  });
  totalEmployees = signal<number>(0);
  presentEmployees = signal<number>(0);
  absentEmployees = signal<number>(0);
  constructor(
    public store: AttendanceStore,
    private notificationService: NotificationService,
    public authService: AuthService,
    private employeeService: EmployeeService
  ) { }
  ngOnInit(): void {
    this.updateTime();
    this.timerInterval = setInterval(() => this.updateTime(), 1000);
    this.store.loadRecords();
    if (this.authService.isAdmin()) {
      this.loadAdminStats();
    }
  }
  loadAdminStats(): void {
    const today = new Date();
    const dateStr = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;
    this.employeeService.getAll(dateStr).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          const employees = res.data;
          this.totalEmployees.set(employees.length);
          const present = employees.filter((e: any) => e.dailyAttendance && e.dailyAttendance.checkInTime).length;
          this.presentEmployees.set(present);
          this.absentEmployees.set(employees.length - present);
        }
      }
    });
  }
  ngOnDestroy(): void {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
    }
  }
  updateTime(): void {
    const now = new Date();
    this.currentTime = now.toLocaleTimeString('vi-VN', {
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    });
    const days = ['Chủ nhật', 'Thứ 2', 'Thứ 3', 'Thứ 4', 'Thứ 5', 'Thứ 6', 'Thứ 7'];
    const dayName = days[now.getDay()];
    this.currentDate = `${dayName}, ${now.toLocaleDateString('vi-VN', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    })}`;
  }
  quickCheckIn(): void {
    const now = new Date();
    const dayOfWeek = now.getDay();
    if (dayOfWeek === SUNDAY || dayOfWeek === SATURDAY) {
      this.notificationService.warning('Hôm nay là cuối tuần! Chỉ được chấm công từ Thứ 2 đến Thứ 6.');
      return;
    }
    const time = now.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
    const dd = String(now.getDate()).padStart(2, '0');
    const mm = String(now.getMonth() + 1).padStart(2, '0');
    const yyyy = now.getFullYear();
    const dateForCompare = `${dd}/${mm}/${yyyy}`;  
    const dateForApi = `${yyyy}-${mm}-${dd}`;       
    const todayRecord = this.store.records().find(r => r.date === dateForCompare);
    if (todayRecord) {
      if (todayRecord.checkOut && todayRecord.checkOut !== '' && todayRecord.checkOut !== '--:--') {
        this.notificationService.warning('Bạn đã chấm công ra ngày hôm nay rồi!');
        return;
      }
      const checkInMinutes = this.parseTimeStr(todayRecord.checkIn);
      const checkOutMinutes = this.parseTimeStr(time);
      const isLate = checkInMinutes > WORK_START_IN_MINUTES || checkOutMinutes < WORK_END_IN_MINUTES;
      const updateData = {
        ...todayRecord,
        workDate: dateForApi,
        checkOut: time,
        status: isLate ? 'Đi trễ' : 'Đúng giờ'
      };
      this.store.updateRecord(todayRecord.id, updateData).then(success => {
        if (success) {
          this.notificationService.success(`Chấm công RA thành công lúc ${time}! Trạng thái: ${updateData.status}`);
        }
      });
    } else {
      const newRecord = {
        workDate: dateForApi,
        date: dateForCompare,
        checkIn: time,
        checkOut: '',
        status: 'Đang làm việc'
      };
      this.store.addRecord(newRecord).then(success => {
        if (success) {
          this.notificationService.success(`Chấm công VÀO thành công lúc ${time}! Đừng quên chấm công ra sau 17:30 nhé.`);
        }
      });
    }
  }
  parseTimeStr(timeStr: string): number {
    if (!timeStr) return 0;
    const parts = timeStr.split(':');
    if (parts.length !== 2) return 0;
    return parseInt(parts[0], 10) * 60 + parseInt(parts[1], 10);
  }
}