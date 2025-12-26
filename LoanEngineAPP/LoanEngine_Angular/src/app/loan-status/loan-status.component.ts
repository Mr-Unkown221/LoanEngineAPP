import { Component, OnInit } from '@angular/core';
import { LoanEngineService } from '../services/loan-engine.service';

@Component({
  selector: 'app-loan-status',
  templateUrl: './loan-status.component.html',
  styleUrls: ['./loan-status.component.css']  
})
export class LoanStatusComponent implements OnInit {

  customers: any[] = [];
  selectedCustomerId: number | null = null;

  applications: any[] = [];
  showTable = false;

  constructor(private service: LoanEngineService) { }

  ngOnInit(): void {
    this.loadCustomers();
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

 
  viewLoanStatus() {
    if (!this.selectedCustomerId) {
      alert('⚠️ Please select a customer');
      return;
    }

    
    this.service.getLoanApplicationsByCustomer(this.selectedCustomerId).subscribe({
      next: (res: any) => {
        this.applications = res;
        this.showTable = true;
      },
      error: () => {
        alert('❌ Failed to load loan status');
      }
    });
  }
}
