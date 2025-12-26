import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { OfficerDocumentsComponent } from './officer-documents/officer-documents.component';
import { LoanDecisionComponent } from './loan/loan-decision/loan-decision.component';
import { LoanStatusComponent } from './loan-status/loan-status.component';

const routes: Routes = [

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: '',
    loadChildren: () =>
      import('./auth/auth.module').then(m => m.AuthRoutingModule)
  },

  {
    path: '',
    loadChildren: () =>
      import('./customer/customer.module').then(m => m.CustomerModule)
  },

  {
    path: '',
    loadChildren: () =>
      import('./loan/loan.module').then(m => m.LoanModule)
  },

  {
    path: 'officer-documents',
    component: OfficerDocumentsComponent
  },

  {
    path: 'decisions',
    component: LoanDecisionComponent
  },

  {
    path: 'loan-status',
    component: LoanStatusComponent
  },

  {
    path: 'loan-decision/:id',
    loadChildren: () =>
      import('./loan/loan.module').then(m => m.LoanModule)
  },

  {
    path: '**',
    redirectTo: 'login'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
