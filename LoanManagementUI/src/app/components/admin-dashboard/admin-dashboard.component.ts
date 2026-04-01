import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="dashboard-wrapper">
      <div class="sidebar">
        <h3 class="p-4">Admin Panel</h3>
        <ul>
          <li [class.active]="currentTab === 'approvals'" (click)="currentTab = 'approvals'">User Approvals</li>
          <li [class.active]="currentTab === 'loans'" (click)="currentTab = 'loans'">Loan Requests</li>
          <li [class.active]="currentTab === 'feedback'" (click)="currentTab = 'feedback'">User Feedback</li>
        </ul>
      </div>

      <div class="main-content">
        <header>
          <h1>Welcome, Administrator</h1>
          <p>Manage system users and loan assignments.</p>
        </header>

        <!-- User Approvals Tab -->
        <section *ngIf="currentTab === 'approvals'" class="card-section animate-fade">
          <h3>Pending Approvals</h3>
          <div class="table-container">
            <table>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Role</th>
                  <th>Status</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let user of pendingUsers">
                  <td>{{ user.name }}</td>
                  <td>{{ user.email }}</td>
                  <td>{{ user.roleName }}</td>
                  <td><span class="badge badge-warning">Pending</span></td>
                  <td>
                    <button (click)="approve(user)" class="btn-sm btn-approve">Approve</button>
                  </td>
                </tr>
                <tr *ngIf="pendingUsers.length === 0">
                  <td colspan="5" class="text-center p-4">No pending approvals found.</td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>

        <!-- Loan Requests Tab -->
        <section *ngIf="currentTab === 'loans'" class="card-section animate-fade">
          <h3>Manage Loan Requests</h3>
          <div class="table-container">
            <table>
              <thead>
                <tr>
                  <th>Loan ID</th>
                  <th>Amount</th>
                  <th>Status</th>
                  <th>Assign Officer</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let loan of loans">
                  <td>#{{ loan.loanId }}</td>
                  <td>${{ loan.amount }}</td>
                  <td><span class="badge" [ngClass]="getBadgeClass(loan.status)">{{ loan.status }}</span></td>
                  <td>
                    <div class="assignment-box" *ngIf="loan.status === 'Pending'">
                      <select [(ngModel)]="selectedOfficerIds[loan.loanId]">
                        <option [ngValue]="undefined" disabled>Select Officer</option>
                        <option *ngFor="let off of officers" [value]="off.officerId">{{ off.name }}</option>
                      </select>
                      <button (click)="assign(loan.loanId)" class="btn-sm btn-primary ml-2">Assign</button>
                    </div>
                    <span *ngIf="loan.status !== 'Pending'" class="text-muted small">Assigned</span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>

        <!-- Feedback Tab -->
        <section *ngIf="currentTab === 'feedback'" class="card-section animate-fade">
          <h3>Customer Feedback</h3>
          <div class="grid-feedback">
            <div *ngFor="let fb of feedbacks" class="feedback-card">
              <div class="fb-header">
                <strong>{{ fb.user?.name }}</strong>
                <span class="fb-date">{{ fb.feedbackDate | date }}</span>
              </div>
              <p>{{ fb.comments }}</p>
            </div>
            <div *ngIf="feedbacks.length === 0" class="text-center p-4">No feedback received.</div>
          </div>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-wrapper { display: flex; min-height: calc(100vh - 70px); background: #F8F9FA; }
    .sidebar { width: 260px; background: #2D3436; color: white; }
    .sidebar h3 { font-weight: 800; border-bottom: 1px solid #444; }
    .sidebar ul { list-style: none; padding: 0; }
    .sidebar li { padding: 1.2rem 1.5rem; cursor: pointer; transition: 0.3s; color: #B2BEC3; }
    .sidebar li:hover { background: #3c4446; color: white; }
    .sidebar li.active { background: #0984E3; color: white; border-left: 5px solid #74b9ff; }
    .main-content { flex: 1; padding: 3rem; overflow-y: auto; }
    header { margin-bottom: 2.5rem; }
    header h1 { font-size: 2.2rem; font-weight: 800; color: #2D3436; margin-bottom: 0.5rem; }
    header p { color: #636E72; }
    .card-section { background: white; padding: 2rem; border-radius: 20px; box-shadow: 0 4px 20px rgba(0,0,0,0.05); }
    .table-container { overflow-x: auto; }
    table { width: 100%; border-collapse: collapse; margin-top: 1rem; }
    th { text-align: left; padding: 1rem; border-bottom: 2px solid #F1F2F6; color: #636E72; font-weight: 600; text-transform: uppercase; font-size: 0.8rem; }
    td { padding: 1.2rem 1rem; border-bottom: 1px solid #F1F2F6; color: #2D3436; vertical-align: middle; }
    .badge { padding: 0.3rem 0.8rem; border-radius: 20px; font-size: 0.75rem; font-weight: 700; text-transform: uppercase; }
    .badge-warning { background: #FFEAA7; color: #D6A000; }
    .badge-success { background: #55EFC4; color: #00B894; }
    .btn-sm { padding: 0.4rem 1rem; border-radius: 8px; border: none; font-size: 0.85rem; font-weight: 600; cursor: pointer; transition: 0.3s; }
    .btn-approve { background: #55EFC4; color: #006266; }
    .btn-approve:hover { background: #00B894; color: white; }
    .btn-primary { background: #0984E3; color: white; }
    .assignment-box { display: flex; align-items: center; }
    select { padding: 0.4rem; border: 1px solid #DFE6E9; border-radius: 8px; }
    .grid-feedback { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 1.5rem; margin-top: 1rem; }
    .feedback-card { background: #FDFDFD; border: 1px solid #F1F2F6; padding: 1.5rem; border-radius: 15px; }
    .fb-header { display: flex; justify-content: space-between; margin-bottom: 1rem; }
    .fb-date { font-size: 0.8rem; color: #B2BEC3; }
    .animate-fade { animation: fadeIn 0.5s ease-in-out; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
  `]
})
export class AdminDashboardComponent implements OnInit {
  currentTab = 'approvals';
  pendingUsers: any[] = [];
  loans: any[] = [];
  officers: any[] = [];
  feedbacks: any[] = [];
  selectedOfficerIds: { [key: number]: number } = {};

  constructor(private adminService: AdminService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData() {
    this.adminService.getUsers().subscribe(users => {
      this.pendingUsers = users.filter((u: any) => !u.isApproved);
    });
    this.adminService.getOfficers().subscribe(offs => this.officers = offs.filter((o: any) => o.isApproved));
    this.adminService.getLoanRequests().subscribe(l => this.loans = l);
    this.adminService.getFeedbacks().subscribe(f => this.feedbacks = f);
  }

  approve(user: any) {
    if (user.roleName === 'Customer') {
      this.adminService.approveCustomer(user.userId).subscribe(() => this.loadData());
    } else {
      this.adminService.approveOfficer(user.userId).subscribe(() => this.loadData());
    }
  }

  assign(loanId: number) {
    const officerId = this.selectedOfficerIds[loanId];
    if (!officerId) return alert('Select an officer first!');
    
    this.adminService.assignBackgroundVerification({ loanId, officerId, remarks: 'Start Verification' }).subscribe(() => {
      alert('Assigned Successfully');
      this.loadData();
    });
  }

  getBadgeClass(status: string) {
    if (status === 'Pending') return 'badge-warning';
    if (status === 'Approved') return 'badge-success';
    return '';
  }
}
