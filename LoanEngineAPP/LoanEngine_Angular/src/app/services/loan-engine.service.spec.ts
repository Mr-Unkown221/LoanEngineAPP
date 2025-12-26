import { TestBed } from '@angular/core/testing';

import { LoanEngineService } from './loan-engine.service';

describe('LoanEngineService', () => {
  let service: LoanEngineService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LoanEngineService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
