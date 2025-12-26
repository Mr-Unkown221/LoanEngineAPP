import { Component } from '@angular/core';
import { LoanEngineService } from '../../services/loan-engine.service';

@Component({
  selector: 'app-application-detail',
  templateUrl: './application-detail.component.html',
  styleUrls: ['./application-detail.component.css']
})
export class ApplicationDetailComponent {

  applicationId!: number;
  application: any;
  audits: any[] = [];

  constructor(private service: LoanEngineService) { }

  loadApplication() {

    this.service.getLoanApplicationById(this.applicationId).subscribe({
      next: (res) => {
        this.application = res;
        this.loadAudits();
      },
      error: () => {
        alert('❌ Application not found');
      }
    });
  }

  loadAudits() {
    this.service.getRuleAudits(this.applicationId).subscribe({
      next: (res) => {
        this.audits = res;
      }
    });
  }
}
