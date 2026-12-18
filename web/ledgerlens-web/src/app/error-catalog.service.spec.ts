import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { AlertService } from './alert.service';
import { ErrorCatalogService } from './error-catalog.service';

describe('Application error catalog', () => {
  const showError = vi.fn().mockResolvedValue(undefined);

  beforeEach(() => {
    showError.mockClear();
    TestBed.configureTestingModule({
      providers: [
        { provide: AlertService, useValue: { showError } },
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
  });

  it('looks up a demo API error and shows the resolved message', () => {
    const errors = TestBed.inject(ErrorCatalogService);
    const http = TestBed.inject(HttpTestingController);
    errors.show(new HttpErrorResponse({
      status: 409,
      error: { code: 'identity_demo.users.Error.email_already_exists', messageArgs: ['synthetic@example.test'] }
    }));

    const request = http.expectOne('/api/error-catalog/v1/error-messages/get-one');
    expect(request.request.body).toEqual({
      code: 'identity_demo.users.Error.email_already_exists',
      values: ['synthetic@example.test']
    });
    request.flush({
      data: { code: 'identity_demo.users.Error.email_already_exists', culture: 'en-US', title: 'Email exists', detail: 'Synthetic email already exists.' },
      meta: { correlationId: 'synthetic' }
    });
    expect(showError).toHaveBeenCalledWith('Email exists',
      'Synthetic email already exists.\nidentity_demo.users.Error.email_already_exists');
    http.verify();
  });

  it('retains demo code and fixed notice when lookup fails', () => {
    const errors = TestBed.inject(ErrorCatalogService);
    const http = TestBed.inject(HttpTestingController);
    errors.show(new HttpErrorResponse({ status: 409, error: { code: 'identity_demo.users.Error.conflict' } }));
    http.expectOne('/api/error-catalog/v1/error-messages/get-one')
      .flush({}, { status: 503, statusText: 'Unavailable' });
    expect(showError).toHaveBeenCalledWith('Message not found in DB.',
      'identity_demo.users.Error.conflict: Message not found in DB.');
    http.verify();
  });

  it('uses safe existing Problem Details during migration of other services', () => {
    const errors = TestBed.inject(ErrorCatalogService);
    const http = TestBed.inject(HttpTestingController);
    errors.show(new HttpErrorResponse({ status: 422, error: {
      code: 'portfolio.validation', title: 'Invalid entry', detail: 'Amount must be positive.'
    } }), 'Could not save.');
    http.expectOne('/api/error-catalog/v1/error-messages/get-one')
      .flush({}, { status: 404, statusText: 'Not Found' });
    expect(showError).toHaveBeenCalledWith('Amount must be positive.',
      'portfolio.validation: Amount must be positive.');
    http.verify();
  });
});
