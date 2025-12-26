import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { CustomerRoutingModule } from './customer-routing.module';
import { CustomerListComponent } from './customer-list/customer-list.component';
import { DocumentsComponent } from '../documents/documents.component';

@NgModule({
  declarations: [
    CustomerListComponent,
    DocumentsComponent
  ],
  imports: [
    CommonModule,          
    FormsModule,
    CustomerRoutingModule
  ]
})
export class CustomerModule { }
