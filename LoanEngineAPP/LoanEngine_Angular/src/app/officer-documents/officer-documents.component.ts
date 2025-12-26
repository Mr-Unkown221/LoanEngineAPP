import { Component, OnInit } from '@angular/core';
import { LoanEngineService } from '../services/loan-engine.service';

@Component({
  selector: 'app-officer-documents',
  templateUrl: './officer-documents.component.html',
  styleUrls: ['./officer-documents.component.css']
})
export class OfficerDocumentsComponent implements OnInit {

  documents: any[] = [];
  message = '';

  constructor(private service: LoanEngineService) { }

  ngOnInit(): void {
    this.loadDocuments();
  }

 
  loadDocuments() {
    this.service.getAllDocuments().subscribe({
      next: (res: any) => {
        this.documents = res;
        this.message = '';
      },
      error: () => {
        this.message = '❌ Failed to load documents';
      }
    });
  }

 
 
  updateStatus(documentId: number, status: 'Verified' | 'Rejected') {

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
        alert('❌ Failed to update document status');
      }
    });
  }


  previewDocument(documentId: number) {
    this.service.downloadDocument(documentId).subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob);
        window.open(url);
      },
      error: () => {
        alert('❌ Failed to preview document');
      }
    });
  }

 
  downloadDocument(documentId: number) {
    this.service.downloadDocument(documentId).subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `document_${documentId}`;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: () => {
        alert('❌ Failed to download document');
      }
    });
  }
}
