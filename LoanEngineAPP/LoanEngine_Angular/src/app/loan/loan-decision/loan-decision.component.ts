import { Component, OnInit } from '@angular/core';
import { LoanEngineService } from '../../services/loan-engine.service';

@Component({
  selector: 'app-loan-decision',
  templateUrl: './loan-decision.component.html',
  styleUrls: ['./loan-decision.component.css']
})
export class LoanDecisionComponent implements OnInit {


  applications: any[] = [];

  
  selectedApplication: any = null;

  decision = {
    status: '',
    finalInterestRate: 0,
    rejectionReason: ''
  };

  constructor(private service: LoanEngineService) { }

  ngOnInit(): void {
    this.loadAllApplications();
  }


  loadAllApplications() {
    this.service.getAllLoanApplications().subscribe({
      next: (res: any) => {
        this.applications = res;
      },
      error: () => {
        alert('❌ Failed to load loan applications');
      }
    });
  }

 
  selectApplication(app: any) {
    this.selectedApplication = app;

    this.decision.status = app.status;
    this.decision.finalInterestRate = app.finalInterestRate ?? 0;
    this.decision.rejectionReason = app.rejectionReason ?? '';
  }

 
  submitDecision() {
    if (!this.selectedApplication) {
      alert('⚠️ Please select an application first');
      return;
    }

    this.service.updateLoanDecision(
      this.selectedApplication.applicationId,
      this.decision.status,
      this.decision.finalInterestRate,
      this.decision.rejectionReason
    ).subscribe({
      next: () => {
        alert('✅ Loan decision updated successfully');
        this.loadAllApplications();
      },
      error: () => {
        alert('❌ Failed to update loan decision');
      }
    });
  }
}
