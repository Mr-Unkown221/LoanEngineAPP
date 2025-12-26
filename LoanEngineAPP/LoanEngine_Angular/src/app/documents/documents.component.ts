import { Component } from '@angular/core';
import { LoanEngineService } from '../services/loan-engine.service';

@Component({
  selector: 'app-documents',
  templateUrl: './documents.component.html',
  styleUrls: ['./documents.component.css']
})
export class DocumentsComponent {

  applicationId: number | null = null;
  documents: any[] = [];
  message = '';

  selectedFile: File | null = null;

  newDocument = {
    documentType: '',
    coverageMonths: 0
  };

  constructor(private service: LoanEngineService) { }

  
  onFileSelected(event: any) {
    if (event.target.files && event.target.files.length > 0) {
      this.selectedFile = event.target.files[0];
    }
  }

  loadDocuments() {
    if (!this.applicationId || this.applicationId <= 0) {
      alert('Please enter a valid Application ID');
      return;
    }

    this.service.getDocumentsByApplication(this.applicationId).subscribe({
      next: (res: any) => {
        this.documents = res;
        this.message = '';
      },
      error: () => {
        this.documents = [];
        this.message = '❌ Failed to load documents';
      }
    });
  }

  
  addDocument() {
    if (!this.applicationId ||
      !this.newDocument.documentType.trim() ||
      this.newDocument.coverageMonths <= 0 ||
      !this.selectedFile) {
      alert('Please fill all fields and select a file');
      return;
    }

    const formData = new FormData();
    formData.append('applicationId', this.applicationId.toString());
    formData.append('documentType', this.newDocument.documentType);
    formData.append('coverageMonths', this.newDocument.coverageMonths.toString());
    formData.append('file', this.selectedFile);

    this.service.addDocument(formData).subscribe({
      next: () => {
        alert('✅ Document uploaded successfully');
        this.newDocument = { documentType: '', coverageMonths: 0 };
        this.selectedFile = null;
        this.loadDocuments();
      },
      error: () => {
        alert('❌ Failed to upload document');
      }
    });
  }

 
  previewDocument(documentId: number) {
    this.service.downloadDocument(documentId).subscribe(blob => {
      const fileURL = URL.createObjectURL(blob);
      window.open(fileURL, '_blank');
    });
  }

  
  downloadDocument(documentId: number) {
    this.service.downloadDocument(documentId).subscribe(blob => {
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `Document_${documentId}`;
      a.click();
      window.URL.revokeObjectURL(url);
    });
  }
}
