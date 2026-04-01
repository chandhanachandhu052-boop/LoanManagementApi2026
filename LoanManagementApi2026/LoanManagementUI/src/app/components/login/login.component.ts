import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, RouterModule],
  template: `
    <div class="login-container">
      <div class="login-card">
        <h2>Welcome Back</h2>
        <p>Login to manage your loans.</p>
        <form [formGroup]="loginForm" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>Email Address</label>
            <input type="email" formControlName="email" placeholder="Enter your email" [ngClass]="{ 'is-invalid': f['email'].touched && f['email'].errors }">
            <div *ngIf="f['email'].touched && f['email'].errors" class="error-msg">Email is required</div>
          </div>
          <div class="form-group">
            <label>Password</label>
            <input type="password" formControlName="password" placeholder="Enter your password" [ngClass]="{ 'is-invalid': f['password'].touched && f['password'].errors }">
            <div *ngIf="f['password'].touched && f['password'].errors" class="error-msg">Password is required</div>
          </div>
          <button type="submit" [disabled]="loginForm.invalid || loading" class="btn-primary">
            {{ loading ? 'Authenticating...' : 'Login' }}
          </button>
          <div *ngIf="error" class="alert-danger">{{ error }}</div>
          <p class="mt-4 text-center">
            Don't have an account? <a routerLink="/register">Register here</a>
          </p>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .login-container {
      height: 100vh;
      display: flex;
      justify-content: center;
      align-items: center;
      background: linear-gradient(135deg, #F0F2F5 0%, #C3CFE2 100%);
    }
    .login-card {
      background: #FFFFFF;
      padding: 3rem;
      border-radius: 20px;
      box-shadow: 0 10px 40px rgba(0, 0, 0, 0.1);
      width: 100%;
      max-width: 450px;
    }
    h2 { font-size: 2rem; margin-bottom: 0.5rem; color: #2D3436; text-align: center; font-weight: 800; }
    p { color: #636E72; margin-bottom: 2rem; text-align: center; }
    .form-group { margin-bottom: 1.5rem; }
    label { display: block; margin-bottom: 0.5rem; font-weight: 500; color: #2D3436; }
    input { width: 100%; padding: 0.8rem 1.2rem; border: 2px solid #DFE6E9; border-radius: 12px; font-size: 1rem; transition: all 0.3s ease; box-sizing: border-box; }
    input:focus { border-color: #0984E3; outline: none; box-shadow: 0 0 0 4px rgba(9, 132, 227, 0.1); }
    .btn-primary { width: 100%; padding: 1rem; background: #0984E3; color: white; border: none; border-radius: 12px; font-size: 1.1rem; font-weight: 600; cursor: pointer; transition: all 0.3s ease; }
    .btn-primary:hover { background: #0771C1; }
    .btn-primary:disabled { background: #B2BEC3; cursor: not-allowed; }
    .error-msg { color: #FF7675; font-size: 0.85rem; margin-top: 0.3rem; }
    .alert-danger { background: #FFEAA7; color: #D63031; padding: 1rem; border-radius: 12px; margin-top: 1rem; font-size: 0.9rem; text-align: center; }
    .text-center { text-align: center; }
    .mt-4 { margin-top: 1.5rem; }
    a { color: #0984E3; text-decoration: none; font-weight: 600; }
    .is-invalid { border-color: #FF7675; }
  `]
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;
  error = '';
  returnUrl: string;

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService
  ) {
    if (this.authService.isLoggedIn()) {
      this.router.navigate(['/']);
    }
    this.loginForm = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';
  }

  get f() { return this.loginForm.controls; }

  onSubmit() {
    if (this.loginForm.invalid) return;

    this.loading = true;
    this.error = '';
    this.authService.login(this.loginForm.value).subscribe({
      next: (res) => {
        const role = this.authService.getRole();
        if (role === 'Admin') this.router.navigate(['/admin']);
        else if (role === 'Customer') this.router.navigate(['/customer']);
        else if (role === 'Officer') this.router.navigate(['/officer']);
        else this.router.navigate([this.returnUrl]);
      },
      error: (err) => {
        this.error = err.error?.message || 'Login failed. Please check your credentials.';
        this.loading = false;
      }
    });
  }
}
