import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OfficerDocumentsComponent } from './officer-documents.component';

describe('OfficerDocumentsComponent', () => {
  let component: OfficerDocumentsComponent;
  let fixture: ComponentFixture<OfficerDocumentsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ OfficerDocumentsComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OfficerDocumentsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
