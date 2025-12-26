import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { CustomerListComponent } from './customer-list/customer-list.component';
import { DocumentsComponent } from '../documents/documents.component';

import { AuthGuard } from '../guards/auth.guard';
import { RoleGuard } from '../guards/role.guard';

const routes: Routes = [
 
  {
    path: 'customers',
    component: CustomerListComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Admin', 'LoanOfficer'] }
  },


  {
    path: 'documents/:id',
    component: DocumentsComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Customer'] }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CustomerRoutingModule { }
