import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="home-hero">
      <div class="hero-content fadeIn">
        <h1>Smart Loan Management</h1>
        <p>Expert financial solutions for your home, car, and education needs. Secure, fast, and transparent.</p>
        <div class="hero-actions" *ngIf="!isLoggedIn()">
          <a routerLink="/login" class="btn btn-primary">Login Now</a>
          <a routerLink="/register" class="btn btn-outline">Create Account</a>
        </div>
        <div class="hero-actions" *ngIf="isLoggedIn()">
           <button (click)="goToDashboard()" class="btn btn-primary">Go to My Dashboard</button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .home-hero {
      height: calc(100vh - 70px);
      display: flex;
      justify-content: center;
      align-items: center;
      background: radial-gradient(circle at top left, #F0F4F8 0%, #D9E2EC 100%);
      text-align: center;
    }
    .hero-content { max-width: 800px; padding: 2rem; }
    h1 { font-size: 4rem; font-weight: 900; color: #102A43; margin-bottom: 1.5rem; letter-spacing: -2px; }
    p { font-size: 1.25rem; color: #486581; margin-bottom: 3rem; line-height: 1.6; }
    .hero-actions { display: flex; gap: 1.5rem; justify-content: center; }
    .btn { padding: 1.2rem 2.5rem; border-radius: 14px; font-size: 1.1rem; font-weight: 700; text-decoration: none; transition: 0.3s; cursor: pointer; border: none; }
    .btn-primary { background: #2B6CB0; color: white; box-shadow: 0 10px 15px -3px rgba(43,108,176,0.3); }
    .btn-primary:hover { background: #2C5282; transform: translateY(-2px); }
    .btn-outline { background: white; color: #2B6CB0; border: 2px solid #2B6CB0; }
    .btn-outline:hover { background: #EBF8FF; }
    .fadeIn { animation: fadeIn 0.8s ease-out; }
    @keyframes fadeIn { from { opacity: 0; transform: scale(0.95); } to { opacity: 1; transform: scale(1); } }
  `]
})
export class HomeComponent {
  constructor(private authService: AuthService, private router: import('@angular/router').Router) {}

  isLoggedIn() {
    return this.authService.isLoggedIn();
  }

  goToDashboard() {
    const role = this.authService.getRole();
    if(role === 'Admin') this.router.navigate(['/admin']);
    else if(role === 'Customer') this.router.navigate(['/customer']);
    else if(role === 'Officer') this.router.navigate(['/officer']);
  }
}
