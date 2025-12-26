import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { LoanEngineService } from '../../services/loan-engine.service';

@Component({
  selector: 'app-apply-loan',
  templateUrl: './apply-loan.component.html',
  styleUrls: ['./apply-loan.component.css']
})
export class ApplyLoanComponent implements OnInit {


  loan = {
    customerId: 0,
    productId: 0,
    appliedAmount: 0,
    tenureMonths: 0
  };

 
  applicationId: number | null = null;

  errorMessage = '';


  customers: any[] = [];
  products: any[] = [];

  constructor(
    private service: LoanEngineService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadCustomers();
    this.loadProducts();
  }

 
  loadCustomers() {
    this.service.getCustomers().subscribe({
      next: (res: any) => {
        this.customers = res;
      },
      error: () => {
        alert('❌ Failed to load customers');
      }
    });
  }

  loadProducts() {
    this.service.getLoanProducts().subscribe({
      next: (res: any) => {
        this.products = res;
      },
      error: () => {
        alert('❌ Failed to load loan products');
      }
    });
  }

 
  applyLoan() {
    this.service.createLoanApplication(this.loan).subscribe({
      next: (res: any) => {
        this.applicationId = res.applicationId;
        this.errorMessage = '';

     
        this.router.navigate(['/documents', this.applicationId]);
      },
      error: () => {
        this.errorMessage = '❌ Failed to create loan application';
      }
    });
  }
}
