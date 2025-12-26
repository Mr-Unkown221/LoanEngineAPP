import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LoanEngineService {


  private baseUrl = 'https://localhost:7138/api/LoanEngine';

  constructor(private http: HttpClient) { }

  getCustomers(): Observable<any> {
    return this.http.get(`https://localhost:7138/api/LoanEngine/GetCustomers`);
  }

  getCustomerById(customerId: number): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetCustomerById?customerId=${customerId}`
    );
  }

  updateCustomerIncome(customerId: number, income: number): Observable<any> {
    return this.http.put(
      `https://localhost:7138/api/LoanEngine/UpdateCustomerIncome?customerId=${customerId}&income=${income}`,
      {}
    );
  }


  getLoanApplicationsByCustomer(customerId: number) {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetLoanApplicationsByCustomer?customerId=${customerId}`
    );
  }

  getRejectedApplicationsCount(
    customerId: number,
    lastMonths: number
  ): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetRejectedApplicationsCount?customerId=${customerId}&lastMonths=${lastMonths}`
    );
  }

  getLoanProducts(): Observable<any> {
    return this.http.get(`https://localhost:7138/api/LoanEngine/GetLoanProducts`);
  }

  getLoanProductById(productId: number): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetLoanProductById?productId=${productId}`
    );
  }

  createLoanApplication(payload: any): Observable<any> {
    return this.http.post(
      `https://localhost:7138/api/LoanEngine/CreateLoanApplication`,
      payload
    );
  }

  getLoanApplicationById(applicationId: number): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetLoanApplicationById?applicationId=${applicationId}`
    );
  }

  getAllDocuments() {
    return this.http.get(
      'https://localhost:7138/api/LoanEngine/GetAllDocuments'
    );
  }

  getAllLoanApplications(): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetLoanApplications`
    );
  }

  downloadDocument(documentId: number) {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/DownloadDocument/${documentId}`,
      { responseType: 'blob' }
    );
  }


  updateLoanDecision(
    applicationId: number,
    status: string,
    finalInterestRate: number | null,
    rejectionReason: string | null
  ): Observable<any> {
    return this.http.put(
      `https://localhost:7138/api/LoanEngine/UpdateLoanDecision?applicationId=${applicationId}&status=${status}&finalInterestRate=${finalInterestRate}&rejectionReason=${rejectionReason}`,
      {}
    );
  }


  addDocument(payload: any): Observable<any> {
    return this.http.post(
      `https://localhost:7138/api/LoanEngine/AddDocument`,
      payload
    );
  }

  getDocumentsByApplication(applicationId: number): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetDocumentsByApplication?applicationId=${applicationId}`
    );
  }

  updateDocumentStatus(payload: any): Observable<any> {
    return this.http.put(
      `https://localhost:7138/api/LoanEngine/UpdateDocumentStatus`,
      payload
    );
  }

  getRuleAudits(applicationId: number): Observable<any> {
    return this.http.get(
      `https://localhost:7138/api/LoanEngine/GetRuleAudits?applicationId=${applicationId}`
    );
  }

  clearRuleAudits(applicationId: number): Observable<any> {
    return this.http.delete(
      `https://localhost:7138/api/LoanEngine/ClearRuleAudits?applicationId=${applicationId}`
    );
  }
}
