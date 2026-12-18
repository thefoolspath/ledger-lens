import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { ErrorCatalogService } from '../../error-catalog.service';
import { IdentityAccessDemoPage } from './identity-access-demo-page';

describe('IdentityAccessDemoPage', () => {
  const show = vi.fn();

  beforeEach(async () => {
    show.mockClear();
    await TestBed.configureTestingModule({
      imports: [IdentityAccessDemoPage],
      providers: [provideHttpClient(), provideHttpClientTesting(),
        { provide: ErrorCatalogService, useValue: { show } }]
    }).compileComponents();
  });

  it('shows a create failure without reporting that the user was saved', () => {
    const fixture = TestBed.createComponent(IdentityAccessDemoPage);
    const page = fixture.componentInstance as unknown as {
      email: string;
      displayName: string;
      create(): void;
    };
    const http = TestBed.inject(HttpTestingController);
    page.email = 'synthetic@example.test';
    page.displayName = 'Synthetic User';
    fixture.detectChanges();

    page.create();
    http.expectOne('/api/identity-demo/v1/users/create').flush(
      { code: 'identity_demo.users.Error.email_already_exists', title: 'Email already exists' },
      { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();

    expect(show).toHaveBeenCalledWith(expect.objectContaining({ status: 409 }));
    expect((fixture.nativeElement as HTMLElement).querySelector('[role="status"]')).toBeNull();
    expect((fixture.nativeElement as HTMLElement).querySelector('[aria-label="Selected synthetic user"]')).toBeNull();
    http.verify();
  });
});
