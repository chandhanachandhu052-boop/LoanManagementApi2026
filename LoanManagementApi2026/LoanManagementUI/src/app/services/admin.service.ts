import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private apiUrl = `${environment.apiUrl}/Admin`;

  constructor(private http: HttpClient) { }

  getUsers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Users`);
  }

  getCustomers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Customers`);
  }

  getOfficers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Officers`);
  }

  approveCustomer(userId: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/ApproveCustomer/${userId}`, {});
  }

  approveOfficer(userId: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/ApproveOfficer/${userId}`, {});
  }

  getLoanRequests(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/LoanRequests`);
  }

  assignBackgroundVerification(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/AssignBackgroundVerification`, data);
  }

  assignLoanVerification(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/AssignLoanVerification`, data);
  }

  getHelpReports(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/HelpReports`);
  }

  getFeedbacks(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Feedbacks`);
  }
}
