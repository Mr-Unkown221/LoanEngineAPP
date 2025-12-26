import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { LoanProductsComponent } from './loan-products/loan-products.component';
import { ApplyLoanComponent } from './apply-loan/apply-loan.component';
import { ApplicationDetailComponent } from './application-detail/application-detail.component';
import { LoanDecisionComponent } from './loan-decision/loan-decision.component';

import { AuthGuard } from '../guards/auth.guard';
import { RoleGuard } from '../guards/role.guard';

const routes: Routes = [


  {
    path: 'loan-products',
    component: LoanProductsComponent,
    canActivate: [AuthGuard]
  },

  
  {
    path: 'apply-loan',
    component: ApplyLoanComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Customer', 'LoanOfficer'] }
  },

 
  {
    path: 'application/:id',
    component: ApplicationDetailComponent,
    canActivate: [AuthGuard]
  },

  
  {
    path: 'loan-decision/:id',
    component: LoanDecisionComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Admin', 'LoanOfficer'] }
  }

];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LoanRoutingModule { }
