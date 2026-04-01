import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CustomerService } from '../../services/customer.service';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  template: `
    <div class="dashboard-wrapper">
      <div class="sidebar">
        <h3>Customer Portal</h3>
        <ul>
          <li [class.active]="currentTab === 'status'" (click)="currentTab = 'status'">My Loans</li>
          <li [class.active]="currentTab === 'apply'" (click)="currentTab = 'apply'">Apply for Loan</li>
          <li [class.active]="currentTab === 'help'" (click)="currentTab = 'help'">Request Help</li>
        </ul>
      </div>

      <div class="main-content">
        <header>
          <h1>Welcome Back!</h1>
          <p>Track your loan status or submit a new application.</p>
        </header>

        <!-- Status Tab -->
        <section *ngIf="currentTab === 'status'" class="card-section animate-fade">
          <h3>Your Applications</h3>
          <div class="table-container">
            <table>
              <thead>
                <tr>
                  <th>Request ID</th>
                  <th>App Category</th>
                  <th>Amount</th>
                  <th>Submission Date</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let loan of myLoans">
                  <td>#{{ loan.requestId }}</td>
                  <td>{{ loan.loan?.loanType || 'N/A' }}</td>
                  <td>${{ loan.loan?.amount || 0 }}</td>
                  <td>{{ loan.requestedDate | date }}</td>
                  <td>
                    <span class="badge" [ngClass]="getBadgeClass(loan.status)">{{ loan.status }}</span>
                  </td>
                </tr>
                <tr *ngIf="myLoans.length === 0">
                   <td colspan="5" class="text-center p-4">You have not applied for any loans yet.</td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>

        <!-- Apply Tab -->
        <section *ngIf="currentTab === 'apply'" class="card-section animate-fade">
          <h3>New Loan Application</h3>
          <form [formGroup]="loanForm" (ngSubmit)="onApply()">
            <div class="form-grid">
              <div class="form-group">
                <label>Loan Type</label>
                <select formControlName="loanType">
                  <option value="Personal Loan">Personal Loan</option>
                  <option value="Education Loan">Education Loan</option>
                  <option value="Home Loan">Home Loan</option>
                  <option value="Car Loan">Car Loan</option>
                </select>
              </div>
              <div class="form-group">
                <label>Amount Requested ($)</label>
                <input type="number" formControlName="amount" placeholder="50000">
              </div>
              <div class="form-group">
                <label>Duration (Months)</label>
                <input type="number" formControlName="duration" placeholder="24">
              </div>
            </div>
            <button type="submit" [disabled]="loanForm.invalid" class="btn-submit">Submit Application</button>
          </form>
        </section>

        <!-- Help/Feedback Tab -->
        <section *ngIf="currentTab === 'help'" class="card-section animate-fade">
          <h3>Submit Feedback</h3>
          <div class="form-group mt-3">
             <label>Share your thoughts</label>
             <textarea [(ngModel)]="feedbackText" placeholder="Write something here..." class="styled-area"></textarea>
          </div>
          <button (click)="submitFeedback()" class="btn-submit mt-2">Send Feedback</button>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-wrapper { display: flex; min-height: calc(100vh - 70px); background: #F4F7F6; }
    .sidebar { width: 260px; background: #FFFFFF; border-right: 1px solid #E1E8ED; padding-top: 2rem; }
    .sidebar h3 { padding: 0 1.5rem; margin-bottom: 2rem; font-weight: 800; color: #2D3436; }
    .sidebar ul { list-style: none; padding: 0; }
    .sidebar li { padding: 1rem 1.5rem; cursor: pointer; color: #636E72; transition: 0.3s; font-weight: 500; }
    .sidebar li:hover { background: #F8F9FA; color: #0984E3; }
    .sidebar li.active { background: #E1F0FF; color: #0984E3; border-right: 4px solid #0984E3; }
    .main-content { flex: 1; padding: 3rem; }
    header h1 { font-weight: 800; font-size: 2.2rem; color: #2D3436; }
    header p { color: #636E72; }
    .card-section { background: white; padding: 2.5rem; border-radius: 24px; box-shadow: 0 4px 30px rgba(0,0,0,0.03); margin-top: 2rem; }
    .table-container { margin-top: 1.5rem; }
    table { width: 100%; border-collapse: collapse; }
    th { text-align: left; padding: 1rem; color: #B2BEC3; font-size: 0.8rem; font-weight: 700; text-transform: uppercase; border-bottom: 1px solid #F1F2F6; }
    td { padding: 1.2rem 1rem; border-bottom: 1px solid #F1F2F6; }
    .badge { padding: 0.4rem 0.8rem; border-radius: 20px; font-weight: 700; font-size: 0.7rem; text-transform: uppercase; }
    .badge-pending { background: #FFEAA7; color: #D6A000; }
    .badge-approved { background: #55EFC4; color: #00B894; }
    .form-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 1.5rem; margin-bottom: 2rem; }
    .form-group label { display: block; margin-bottom: 0.5rem; font-weight: 600; color: #2D3436; }
    input, select, textarea { width: 100%; padding: 0.8rem; border: 1px solid #DFE6E9; border-radius: 12px; }
    .btn-submit { background: #0984E3; color: white; border: none; padding: 1rem 2rem; border-radius: 12px; font-weight: 700; cursor: pointer; transition: 0.3s; }
    .btn-submit:hover { background: #0771C1; box-shadow: 0 4px 15px rgba(9,132,227,0.3); }
    .styled-area { height: 120px; resize: vertical; }
    .animate-fade { animation: fadeIn 0.4s ease-out; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(5px); } to { opacity: 1; transform: translateY(0); } }
  `]
})
export class CustomerDashboardComponent implements OnInit {
  currentTab = 'status';
  myLoans: any[] = [];
  loanForm: FormGroup;
  feedbackText = '';

  constructor(private customerService: CustomerService, private fb: FormBuilder) {
    this.loanForm = this.fb.group({
      loanType: ['Personal Loan', Validators.required],
      amount: [10000, [Validators.required, Validators.min(100)]],
      duration: [12, [Validators.required, Validators.min(1)]]
    });
  }

  ngOnInit(): void {
    this.loadLoans();
  }

  loadLoans() {
    this.customerService.getLoanRequests().subscribe(res => this.myLoans = res);
  }

  onApply() {
    this.customerService.applyLoan(this.loanForm.value).subscribe(() => {
      alert('Application Submitted Successfully!');
      this.currentTab = 'status';
      this.loadLoans();
    });
  }

  submitFeedback() {
    if (!this.feedbackText) return;
    this.customerService.addFeedback({ comments: this.feedbackText }).subscribe(() => {
      alert('Feedback Sent!');
      this.feedbackText = '';
    });
  }

  getBadgeClass(status: string) {
    return status === 'Pending' ? 'badge-pending' : 'badge-approved';
  }
}
