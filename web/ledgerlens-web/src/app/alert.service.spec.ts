import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { AlertService } from './alert.service';

describe('Application alert', () => {
  it('shows error values as text in a dismissible dialog', async () => {
    vi.stubGlobal('matchMedia', () => ({
      matches: false,
      addListener() {},
      removeListener() {},
      addEventListener() {},
      removeEventListener() {}
    }));
    vi.stubGlobal('scrollTo', () => {});
    TestBed.configureTestingModule({});
    const alert = TestBed.inject(AlertService);
    const pending = alert.showError('<b>User error</b>', '<b>Synthetic value</b>');

    await vi.waitFor(() => {
      expect(document.querySelector('.swal2-popup')?.textContent).toContain('<b>Synthetic value</b>');
    });
    expect(document.querySelector('.swal2-popup b')).toBeNull();
    (document.querySelector('.swal2-confirm') as HTMLButtonElement).click();
    await pending;
    vi.unstubAllGlobals();
  });
});
