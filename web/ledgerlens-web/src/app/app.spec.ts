import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { App, formatMoney, formatPercent, formatQuantity } from './app';
import { LedgerLensApiRoutes } from './api-routes';
import { ErrorCatalogService } from './error-catalog.service';
import { vi } from 'vitest';

describe('App', () => {
  const showError = vi.fn();

  beforeEach(async () => {
    showError.mockClear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting(),
        { provide: ErrorCatalogService, useValue: { show: showError } }]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render the portfolio ledger title', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Portfolio ledger');
  });

  it('should trim user-entered text before sending a create request', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance as unknown as {
      portfolioName: string;
      createPortfolio(): void;
    };
    const http = TestBed.inject(HttpTestingController);

    app.portfolioName = '  Long-term growth  ';
    app.createPortfolio();

    const request = http.expectOne(LedgerLensApiRoutes.PortfoliosCreate);
    expect(request.request.body).toEqual({
      name: 'Long-term growth',
      baseCurrency: 'USD',
      reportingCurrency: 'THB'
    });
  });

  it('routes portfolio operation failures to the application error service', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance as unknown as { portfolioName: string; createPortfolio(): void };
    const http = TestBed.inject(HttpTestingController);
    app.portfolioName = 'Synthetic portfolio';
    app.createPortfolio();
    http.expectOne(LedgerLensApiRoutes.PortfoliosCreate).flush(
      { code: 'portfolio.Error.invalid', detail: 'Synthetic validation error.' },
      { status: 400, statusText: 'Bad Request' });
    expect(showError).toHaveBeenCalledWith(expect.anything(),
      'Could not create the portfolio. Check fixed-user configuration and try again.');
  });

  it('should keep simulation visibly separated from real activity', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const buttons = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
    const simulationButton = buttons.find(button => button.textContent?.includes('จำลอง'));
    simulationButton?.click();
    fixture.detectChanges();
    const warning = (fixture.nativeElement as HTMLElement).querySelector('.simulation-warning');
    expect(warning?.textContent).toContain('ไม่มีการส่งคำสั่งซื้อจริง');
    expect(warning?.textContent).toContain('ไม่เปลี่ยนเงินสด');
  });

  it('should format simulation values without floating-point artifacts', () => {
    expect(formatMoney(999.9999999999)).toBe('1,000.00');
    expect(formatMoney(3.1e-11)).toBe('0.00');
    expect(formatQuantity(5.547850208044)).toBe('5.547850208044');
    expect(formatPercent(3.10000000000031e-12)).toBe('0.00');
  });
});
