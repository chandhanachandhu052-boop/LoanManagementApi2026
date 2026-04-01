import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OfficerService {
  private apiUrl = `${environment.apiUrl}/Officer`;

  constructor(private http: HttpClient) { }

  getBackgroundVerifications(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/AssignedBackgroundVerifications`);
  }

  getLoanVerifications(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/AssignedLoanVerifications`);
  }

  updateBackgroundVerification(id: number, data: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/UpdateBackgroundVerification/${id}`, data);
  }

  updateLoanVerification(id: number, data: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/UpdateLoanVerification/${id}`, data);
  }
}
