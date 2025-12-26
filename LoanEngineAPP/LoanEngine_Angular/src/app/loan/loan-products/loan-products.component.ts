import { Component, OnInit } from '@angular/core';
import { LoanEngineService } from '../../services/loan-engine.service';

@Component({
  selector: 'app-loan-products',
  templateUrl: './loan-products.component.html',
  styleUrls: ['./loan-products.component.css']
})
export class LoanProductsComponent implements OnInit {

  products: any[] = [];

  constructor(private service: LoanEngineService) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts() {
    this.service.getLoanProducts().subscribe({
      next: (res) => {
        this.products = res;
      },
      error: () => {
        alert('❌ Failed to load loan products');
      }
    });
  }
}
