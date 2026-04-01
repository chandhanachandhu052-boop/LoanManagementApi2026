import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OfficerService } from '../../services/officer.service';

@Component({
  selector: 'app-officer-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="dashboard-wrapper">
      <div class="sidebar">
        <h3>Officer Console</h3>
        <ul>
          <li [class.active]="currentTab === 'bg'" (click)="currentTab = 'bg'">Background Checks</li>
          <li [class.active]="currentTab === 'loan'" (click)="currentTab = 'loan'">Loan Validations</li>
        </ul>
      </div>

      <div class="main-content">
        <header>
          <h1>Verification Queue</h1>
          <p>Review and update your assigned verification tasks.</p>
        </header>

        <!-- Background Verifications -->
        <section *ngIf="currentTab === 'bg'" class="card-section animate-fade">
          <h3>Background Verification Tasks</h3>
          <div class="grid-tasks">
            <div *ngFor="let task of bgTasks" class="task-card">
              <div class="task-info">
                <span class="task-id">#{{ task.verificationId }}</span>
                <h4>Loan #{{ task.loanId }}</h4>
                <p><strong>Customer:</strong> {{ task.loan?.customer?.user?.name }}</p>
                <div class="status-msg">Current Status: <span class="badge">{{ task.status }}</span></div>
              </div>
              <div class="task-actions">
                <textarea [(ngModel)]="remarks[task.verificationId]" placeholder="Enter verification remarks..."></textarea>
                <div class="action-buttons">
                  <button (click)="updateBG(task.verificationId, 'Verified')" class="btn-verify">Mark Verified</button>
                  <button (click)="updateBG(task.verificationId, 'Rejected')" class="btn-reject">Flag Issue</button>
                </div>
              </div>
            </div>
            <div *ngIf="bgTasks.length === 0" class="text-center p-4 w-full">No background checks assigned to you.</div>
          </div>
        </section>

        <!-- Loan Verifications -->
        <section *ngIf="currentTab === 'loan'" class="card-section animate-fade">
          <h3>Loan Eligibility Checks</h3>
          <div class="grid-tasks">
            <div *ngFor="let task of loanTasks" class="task-card">
              <div class="task-info">
                <span class="task-id">#{{ task.loanVerificationId }}</span>
                <h4>Loan #{{ task.loanId }}</h4>
                <p><strong>Customer:</strong> {{ task.loan?.customer?.user?.name }}</p>
                <div class="status-msg">Status: <span class="badge">{{ task.status }}</span></div>
              </div>
              <div class="task-actions">
                <textarea [(ngModel)]="remarks[task.loanVerificationId]" placeholder="Enter eligibility remarks..."></textarea>
                <div class="action-buttons">
                  <button (click)="updateLoan(task.loanVerificationId, 'Verified')" class="btn-verify">Approve Verify</button>
                  <button (click)="updateLoan(task.loanVerificationId, 'Rejected')" class="btn-reject">Decline Verify</button>
                </div>
              </div>
            </div>
            <div *ngIf="loanTasks.length === 0" class="text-center p-4 w-full">No loan validations assigned to you.</div>
          </div>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-wrapper { display: flex; min-height: calc(100vh - 70px); background: #F0F4F8; }
    .sidebar { width: 260px; background: #1E293B; color: #94A3B8; padding-top: 2rem; }
    .sidebar h3 { padding: 0 1.5rem; margin-bottom: 2rem; font-weight: 800; color: #F1F5F9; }
    .sidebar ul { list-style: none; padding: 0; }
    .sidebar li { padding: 1rem 1.5rem; cursor: pointer; transition: 0.3s; }
    .sidebar li:hover { background: #334155; color: #F8FAFC; }
    .sidebar li.active { background: #38BDF8; color: #075985; border-radius: 0 25px 25px 0; margin-right: 15px; font-weight: 700; }
    .main-content { flex: 1; padding: 3rem; }
    header h1 { font-weight: 800; font-size: 2.2rem; color: #1E293B; }
    header p { color: #64748B; }
    .card-section { background: white; padding: 2rem; border-radius: 24px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); margin-top: 2rem; }
    .grid-tasks { display: grid; grid-template-columns: repeat(auto-fill, minmax(320px, 1fr)); gap: 2rem; margin-top: 1.5rem; }
    .task-card { background: #F8FAFC; border: 1px solid #E2E8F0; padding: 1.5rem; border-radius: 20px; display: flex; flex-direction: column; justify-content: space-between; gap: 1rem; }
    .task-id { background: #E2E8F0; color: #475569; padding: 0.2rem 0.6rem; border-radius: 6px; font-size: 0.75rem; font-weight: 700; }
    h4 { margin: 0.5rem 0 0; color: #0F172A; }
    textarea { width: 100%; border: 1px solid #CBD5E1; border-radius: 12px; padding: 0.8rem; margin: 1rem 0; height: 80px; font-family: inherit; box-sizing: border-box; }
    .action-buttons { display: flex; gap: 1rem; }
    button { flex: 1; padding: 0.8rem; border: none; border-radius: 10px; font-weight: 700; cursor: pointer; transition: 0.3s; }
    .btn-verify { background: #10B981; color: white; }
    .btn-verify:hover { background: #059669; }
    .btn-reject { background: #EF4444; color: white; }
    .btn-reject:hover { background: #DC2626; }
    .badge { color: #0369A1; font-weight: 700; }
    .animate-fade { animation: slideUp 0.5s ease-out; }
    @keyframes slideUp { from { opacity: 0; transform: translateY(15px); } to { opacity: 1; transform: translateY(0); } }
    .w-full { grid-column: 1 / -1; }
  `]
})
export class OfficerDashboardComponent implements OnInit {
  currentTab = 'bg';
  bgTasks: any[] = [];
  loanTasks: any[] = [];
  remarks: { [key: number]: string } = {};

  constructor(private officerService: OfficerService) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks() {
    this.officerService.getBackgroundVerifications().subscribe(res => this.bgTasks = res);
    this.officerService.getLoanVerifications().subscribe(res => this.loanTasks = res);
  }

  updateBG(id: number, status: string) {
    const remark = this.remarks[id] || '';
    this.officerService.updateBackgroundVerification(id, { status, remarks: remark }).subscribe(() => {
      alert('Background updated');
      this.loadTasks();
    });
  }

  updateLoan(id: number, status: string) {
    const remark = this.remarks[id] || '';
    this.officerService.updateLoanVerification(id, { status, remarks: remark }).subscribe(() => {
      alert('Loan Eligibility updated');
      this.loadTasks();
    });
  }
}
