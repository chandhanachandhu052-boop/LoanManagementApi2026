import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {
  private apiUrl = `${environment.apiUrl}/Customer`;

  constructor(private http: HttpClient) { }

  applyLoan(loanData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/ApplyLoan`, loanData);
  }

  getLoanRequests(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/LoanRequests`);
  }

  getLoans(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Loans`);
  }

  addHelpReport(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/HelpReport`, data);
  }

  addFeedback(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/Feedback`, data);
  }
}
