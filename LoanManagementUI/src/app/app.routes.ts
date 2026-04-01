import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { AdminDashboardComponent } from './components/admin-dashboard/admin-dashboard.component';
import { CustomerDashboardComponent } from './components/customer-dashboard/customer-dashboard.component';
import { OfficerDashboardComponent } from './components/officer-dashboard/officer-dashboard.component';
import { AuthGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { 
    path: 'admin', 
    component: AdminDashboardComponent, 
    canActivate: [AuthGuard], 
    data: { role: 'Admin' } 
  },
  { 
    path: 'customer', 
    component: CustomerDashboardComponent, 
    canActivate: [AuthGuard], 
    data: { role: 'Customer' } 
  },
  { 
    path: 'officer', 
    component: OfficerDashboardComponent, 
    canActivate: [AuthGuard], 
    data: { role: 'Officer' } 
  },
  { path: '**', redirectTo: '' }
];
