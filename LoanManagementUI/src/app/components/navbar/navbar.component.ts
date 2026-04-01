import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <nav class="navbar">
      <div class="nav-brand">
        <a routerLink="/">LMS Pro</a>
      </div>
      <ul class="nav-links">
        <li *ngIf="!isLoggedIn()"><a routerLink="/login">Login</a></li>
        <li *ngIf="!isLoggedIn()"><a routerLink="/register">Register</a></li>
        
        <li *ngIf="isLoggedIn() && getRole() === 'Admin'"><a routerLink="/admin">Dashboard</a></li>
        <li *ngIf="isLoggedIn() && getRole() === 'Customer'"><a routerLink="/customer">Dashboard</a></li>
        <li *ngIf="isLoggedIn() && getRole() === 'Officer'"><a routerLink="/officer">Dashboard</a></li>
        
        <li *ngIf="isLoggedIn()"><a (click)="logout()" class="logout-btn">Logout</a></li>
      </ul>
    </nav>
  `,
  styles: [`
    .navbar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1rem 5%;
      background: rgba(255, 255, 255, 0.95);
      backdrop-filter: blur(10px);
      box-shadow: 0 4px 30px rgba(0, 0, 0, 0.1);
      position: sticky;
      top: 0;
      z-index: 1000;
    }
    .nav-brand a {
      font-size: 1.5rem;
      font-weight: 800;
      color: #2D3436;
      text-decoration: none;
      letter-spacing: -1px;
    }
    .nav-links {
      display: flex;
      list-style: none;
      gap: 2rem;
      align-items: center;
    }
    .nav-links a {
      text-decoration: none;
      color: #636E72;
      font-weight: 500;
      transition: all 0.3s ease;
      cursor: pointer;
    }
    .nav-links a:hover {
      color: #0984E3;
    }
    .logout-btn {
      background: #FF7675;
      color: white !important;
      padding: 0.5rem 1.2rem;
      border-radius: 8px;
    }
    .logout-btn:hover {
      background: #D63031 !important;
    }
  `]
})
export class NavbarComponent implements OnInit {
  constructor(private authService: AuthService) {}

  ngOnInit(): void {}

  isLoggedIn() {
    return this.authService.isLoggedIn();
  }

  getRole() {
    return this.authService.getRole();
  }

  logout() {
    this.authService.logout();
  }
}
