import { Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin/admin-layout/admin-layout.component';
import { ConsultationsComponent } from './admin/consultation-management/consultation.component';
import { EmployeeManagementComponent } from './admin/employee-management/employee-management.component';
import { EmployeeLayoutComponent } from './employee/employee-layout/employee-layout.component';
import { CustomersComponent } from './employee/customer-management/customer.component';
import { DashboardComponent as EmployeeDashboardComponent } from './employee/dashboard/dashboard.component';
import { HomeComponent } from './customer/home/home.component';
import { LoginComponent } from './auth/login/login.component';
import { RegisterComponent } from './customer/register/register.component';
import { SignupComponent } from './auth/signup/signup.component';
import { roleGuard } from './auth/role.guard';

// Keep admin, employee, and public pages in separate route groups.
export const routes: Routes = [
  {
    path: 'admin', component: AdminLayoutComponent, canActivate: [roleGuard('Quản trị viên')], children: [
      // Keep old dashboard URLs working after removing the admin dashboard page.
      { path: 'dashboard', pathMatch: 'full', redirectTo: 'consultations' },
      { path: 'consultations', component: ConsultationsComponent },
      { path: 'customers', pathMatch: 'full', redirectTo: 'consultations' },
      { path: 'employees', component: EmployeeManagementComponent },
      { path: '', pathMatch: 'full', redirectTo: 'consultations' }
    ]
  },
  {
    path: 'employee', component: EmployeeLayoutComponent, canActivate: [roleGuard('Nhân viên')], children: [
      { path: 'dashboard', component: EmployeeDashboardComponent },
      { path: 'customers', component: CustomersComponent },
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' }
    ]
  },
  { path: 'login', component: LoginComponent },
  { path: 'signup', component: SignupComponent },
  { path: 'register', component: RegisterComponent, canActivate: [roleGuard('Khách hàng')] },
  { path: '', pathMatch: 'full', component: HomeComponent },
  { path: '**', redirectTo: '' }
];
