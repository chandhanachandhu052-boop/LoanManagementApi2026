import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, RouterModule],
  template: `
    <div class="register-container">
      <div class="register-card">
        <h2>Join LMS Pro</h2>
        <p>Create your account to get started.</p>
        <form [formGroup]="registerForm" (ngSubmit)="onSubmit()">
          <div class="form-row">
            <div class="form-group">
              <label>Full Name</label>
              <input type="text" formControlName="name" placeholder="John Doe" [ngClass]="{ 'is-invalid': f['name'].touched && f['name'].errors }">
              <div *ngIf="f['name'].touched && f['name'].errors" class="error-msg">Full name is required</div>
            </div>
            <div class="form-group">
              <label>Email Address</label>
              <input type="email" formControlName="email" placeholder="john@example.com" [ngClass]="{ 'is-invalid': f['email'].touched && f['email'].errors }">
              <div *ngIf="f['email'].touched && f['email'].errors" class="error-msg">Valid email is required</div>
            </div>
          </div>
          <div class="form-row">
            <div class="form-group">
              <label>Password</label>
              <input type="password" formControlName="password" placeholder="Min 6 characters" [ngClass]="{ 'is-invalid': f['password'].touched && f['password'].errors }">
              <div *ngIf="f['password'].touched && f['password'].errors" class="error-msg">Password (min 6 chars) is required</div>
            </div>
            <div class="form-group">
              <label>Role</label>
              <select formControlName="roleName" class="select-role" [ngClass]="{ 'is-invalid': f['roleName'].touched && f['roleName'].errors }">
                <option value="">Select Role</option>
                <option value="Customer">Customer</option>
                <option value="Officer">Officer</option>
                <option value="Admin">Admin</option>
              </select>
            </div>
          </div>

          <div *ngIf="f['roleName'].value === 'Customer'" class="role-fields">
             <div class="form-group">
              <label>Living Address</label>
              <input type="text" formControlName="address" placeholder="123 Main St">
            </div>
            <div class="form-row">
              <div class="form-group">
                <label>Phone Number</label>
                <input type="text" formControlName="phone" placeholder="+1 234 567 890">
              </div>
              <div class="form-group">
                <label>Annual Income ($)</label>
                <input type="number" formControlName="income" placeholder="75000">
              </div>
            </div>
          </div>

          <div *ngIf="f['roleName'].value === 'Officer'" class="role-fields">
            <div class="form-group">
              <label>Years of Experience</label>
              <input type="number" formControlName="experience" placeholder="5">
            </div>
          </div>

          <button type="submit" [disabled]="registerForm.invalid || loading" class="btn-primary">
            {{ loading ? 'Creating Account...' : 'Create Account' }}
          </button>
          <div *ngIf="error" class="alert-danger">{{ error }}</div>
          <p class="mt-4 text-center">
            Already have an account? <a routerLink="/login">Login here</a>
          </p>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .register-container {
      min-height: 100vh;
      display: flex;
      justify-content: center;
      align-items: center;
      background: linear-gradient(135deg, #F0F2F5 0%, #C3CFE2 100%);
      padding: 2rem;
      box-sizing: border-box;
    }
    .register-card {
      background: #FFFFFF;
      padding: 3rem;
      border-radius: 20px;
      box-shadow: 0 10px 40px rgba(0, 0, 0, 0.1);
      width: 100%;
      max-width: 650px;
    }
    h2 { font-size: 2rem; margin-bottom: 0.5rem; color: #2D3436; text-align: center; font-weight: 800; }
    p { color: #636E72; margin-bottom: 2rem; text-align: center; }
    .form-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1.5rem; margin-bottom: 1rem; }
    .form-group { margin-bottom: 1.5rem; }
    label { display: block; margin-bottom: 0.5rem; font-weight: 500; color: #2D3436; }
    input, select { width: 100%; padding: 0.8rem 1.2rem; border: 2px solid #DFE6E9; border-radius: 12px; font-size: 1rem; transition: all 0.3s ease; box-sizing: border-box; }
    input:focus, select:focus { border-color: #0984E3; outline: none; box-shadow: 0 0 0 4px rgba(9, 132, 227, 0.1); }
    .role-fields { background: #F8F9FA; padding: 1.5rem; border-radius: 12px; margin-bottom: 1.5rem; border: 1px solid #E9ECEF; }
    .btn-primary { width: 100%; padding: 1rem; background: #0984E3; color: white; border: none; border-radius: 12px; font-size: 1.1rem; font-weight: 600; cursor: pointer; transition: all 0.3s ease; margin-top: 1rem; }
    .btn-primary:hover { background: #0771C1; }
    .btn-primary:disabled { background: #B2BEC3; cursor: not-allowed; }
    .error-msg { color: #FF7675; font-size: 0.85rem; margin-top: 0.3rem; }
    .alert-danger { background: #FFEAA7; color: #D63031; padding: 1rem; border-radius: 12px; margin-top: 1rem; font-size: 0.9rem; text-align: center; }
    .text-center { text-align: center; }
    .mt-4 { margin-top: 1.5rem; }
    a { color: #0984E3; text-decoration: none; font-weight: 600; }
    .is-invalid { border-color: #FF7675; }
    @media (max-width: 600px) { .form-row { grid-template-columns: 1fr; } }
  `]
})
export class RegisterComponent {
  registerForm: FormGroup;
  loading = false;
  error = '';

  constructor(
    private formBuilder: FormBuilder,
    private router: Router,
    private authService: AuthService
  ) {
    this.registerForm = this.formBuilder.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      roleName: ['', Validators.required],
      address: [''],
      phone: [''],
      income: [0],
      experience: [0]
    });
  }

  get f() { return this.registerForm.controls; }

  onSubmit() {
    if (this.registerForm.invalid) return;

    this.loading = true;
    this.error = '';
    this.authService.register(this.registerForm.value).subscribe({
      next: (res) => {
        this.router.navigate(['/login'], { queryParams: { registered: true } });
      },
      error: (err) => {
        this.error = err.error?.message || 'Registration failed. Try again.';
        this.loading = false;
      }
    });
  }
}
