import { Component, OnInit } from '@angular/core';
import { LoanEngineService } from '../../services/loan-engine.service';

@Component({
  selector: 'app-customer-list',
  templateUrl: './customer-list.component.html',
  styleUrls: ['./customer-list.component.css']
})
export class CustomerListComponent implements OnInit {

  customers: any[] = [];

  constructor(private service: LoanEngineService) { }

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers() {
    this.service.getCustomers().subscribe({
      next: (res) => {
        this.customers = res;
      },
      error: () => {
        alert('❌ Failed to load customers');
      }
    });
  }
}
