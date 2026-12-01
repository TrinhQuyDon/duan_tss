import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthApiService, EmployeeAccount } from '../../auth-api.service';

@Component({
  standalone: true,
  imports: [FormsModule],
  templateUrl: './employee-management.component.html',
  styleUrl: './employee-management.component.css'
})
export class EmployeeManagementComponent implements OnInit {
  private readonly api = inject(AuthApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  // Danh sách tài khoản, mục đang sửa và dữ liệu tạm của form.
  employees: EmployeeAccount[] = [];
  selected: EmployeeAccount | null = null;
  query = '';
  draft = this.emptyDraft();
  loading = true;
  saving = false;
  errorMessage = '';
  saveMessage = '';

  // Tải danh sách nhân viên khi vào trang.
  ngOnInit() {
    this.loadEmployees();
  }

  // Tìm nhân viên theo họ tên hoặc tên đăng nhập, không phân biệt chữ hoa/thường.
  get filteredEmployees(): EmployeeAccount[] {
    const query = this.query.trim().toLocaleLowerCase('vi');
    return this.employees.filter(employee =>
      !query || `${employee.name} ${employee.username}`.toLocaleLowerCase('vi').includes(query)
    );
  }

  // Form ở chế độ sửa khi đã chọn một tài khoản trong danh sách.
  get isEditing(): boolean {
    return this.selected !== null;
  }

  // Tải lại danh sách và giữ/chọn tài khoản theo ID nếu còn trong kết quả.
  loadEmployees(selectId?: number) {
    this.loading = true;
    this.errorMessage = '';
    this.changeDetector.markForCheck();
    this.api.getEmployees().subscribe({
      next: employees => {
        this.employees = employees;
        this.selected = employees.find(employee => employee.id === (selectId ?? this.selected?.id)) ?? null;
        if (this.selected) {
          this.draft = {
            name: this.selected.name,
            username: this.selected.username,
            email: this.selected.email,
            phone: this.selected.phone,
            password: ''
          };
        } else {
          this.draft = this.emptyDraft();
        }
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.errorMessage = error?.error?.message ?? 'Không tải được tài khoản nhân viên.';
        this.loading = false;
        this.changeDetector.markForCheck();
      }
    });
  }

  // Nạp thông tin nhân viên vào form và xóa các thông báo cũ.
  selectEmployee(employee: EmployeeAccount) {
    this.selected = employee;
    this.draft = {
      name: employee.name,
      username: employee.username,
      email: employee.email,
      phone: employee.phone,
      password: ''
    };
    this.errorMessage = '';
    this.saveMessage = '';
  }

  // Đưa form về trạng thái tạo tài khoản mới.
  startCreate() {
    this.selected = null;
    this.draft = this.emptyDraft();
    this.errorMessage = '';
    this.saveMessage = '';
  }

  // Gọi API tạo mới hoặc cập nhật; mật khẩu bỏ trống khi sửa sẽ được giữ nguyên.
  saveEmployee() {
    if (this.saving) return;
    this.saving = true;
    this.errorMessage = '';
    this.saveMessage = '';

    const name = this.draft.name.trim();
    const username = this.draft.username.trim();
    if (!this.selected) {
      this.api.createEmployee({
        name,
        username,
        email: this.draft.email.trim(),
        phone: this.draft.phone.trim(),
        password: this.draft.password
      }).subscribe({
        next: result => {
          this.saving = false;
          this.saveMessage = 'Đã tạo tài khoản nhân viên.';
          this.changeDetector.markForCheck();
          this.loadEmployees(result.id);
        },
        error: error => {
          this.saving = false;
          this.errorMessage = error?.error?.message ?? 'Không tạo được tài khoản nhân viên.';
          this.changeDetector.markForCheck();
        }
      });
      return;
    }

    const employeeId = this.selected.id;
    this.api.updateEmployee(employeeId, {
      name,
      username,
      email: this.draft.email.trim(),
      phone: this.draft.phone.trim(),
      password: this.draft.password || undefined
    }).subscribe({
      next: () => {
        this.saving = false;
        this.saveMessage = 'Đã cập nhật tài khoản nhân viên.';
        this.changeDetector.markForCheck();
        this.loadEmployees(employeeId);
      },
      error: error => {
        this.saving = false;
        this.errorMessage = error?.error?.message ?? 'Không cập nhật được tài khoản nhân viên.';
        this.changeDetector.markForCheck();
      }
    });
  }

  // Xóa tài khoản sau xác nhận; backend từ chối nếu tài khoản đang được phân công.
  deleteEmployee(employee: EmployeeAccount) {
    if (!window.confirm(`Xóa tài khoản "${employee.username}"?`)) return;

    this.errorMessage = '';
    this.saveMessage = '';
    this.api.deleteEmployee(employee.id).subscribe({
      next: () => {
        if (this.selected?.id === employee.id) {
          this.selected = null;
          this.draft = this.emptyDraft();
        }
        this.saveMessage = 'Đã xóa tài khoản nhân viên.';
        this.changeDetector.markForCheck();
        this.loadEmployees();
      },
      error: error => {
        this.errorMessage = error?.error?.message ?? 'Không xóa được tài khoản nhân viên.';
        this.changeDetector.markForCheck();
      }
    });
  }

  // Trả về bộ giá trị ban đầu để mở form tạo mới hoặc xóa trạng thái đang sửa.
  private emptyDraft() {
    return { name: '', username: '', email: '', phone: '', password: '' };
  }
}
