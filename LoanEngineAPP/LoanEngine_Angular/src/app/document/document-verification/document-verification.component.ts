import { Component } from '@angular/core';
import { LoanEngineService } from '../../services/loan-engine.service';

@Component({
  selector: 'app-document-verification',
  templateUrl: './document-verification.component.html',
  styleUrls: ['./document-verification.component.css']
})
export class DocumentVerificationComponent {

  applicationId!: number;
  documents: any[] = [];

  constructor(private service: LoanEngineService) { }

  loadDocuments() {
    this.service.getDocumentsByApplication(this.applicationId).subscribe({
      next: (res) => {
        this.documents = res;
      },
      error: () => {
        alert('❌ Failed to load documents');
      }
    });
  }

  updateStatus(documentId: number, status: string) {

    const payload = {
      documentId: documentId,
      status: status
    };

    this.service.updateDocumentStatus(payload).subscribe({
      next: () => {
        alert(`✅ Document ${status}`);
        this.loadDocuments(); 
      },
      error: () => {
        alert('❌ Failed to update status');
      }
    });
  }
}
