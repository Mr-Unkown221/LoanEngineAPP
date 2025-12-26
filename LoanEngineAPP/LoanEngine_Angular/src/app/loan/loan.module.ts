import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { LoanRoutingModule } from './loan-routing.module';

import { LoanProductsComponent } from './loan-products/loan-products.component';
import { ApplyLoanComponent } from './apply-loan/apply-loan.component';
import { ApplicationDetailComponent } from './application-detail/application-detail.component';
import { LoanDecisionComponent } from './loan-decision/loan-decision.component';

@NgModule({
  declarations: [
    LoanProductsComponent,
    ApplyLoanComponent,
    ApplicationDetailComponent,
    LoanDecisionComponent
  ],
  imports: [
    CommonModule,   
    FormsModule,    
    LoanRoutingModule
  ]
})
export class LoanModule { }
