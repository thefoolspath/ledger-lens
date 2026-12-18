import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { ApiResponse, apiProblemMessage } from './api-response';
import { AlertService } from './alert.service';

export interface ErrorCatalogMessage {
  readonly code: string;
  readonly culture: string;
  readonly title: string;
  readonly detail: string;
}

const missingMessage = 'Message not found in DB.';
const networkCode = 'client.Error.network';

@Injectable({ providedIn: 'root' })
export class ErrorCatalogService {
  private readonly http = inject(HttpClient);
  private readonly alerts = inject(AlertService);

  show(error: unknown, fallback = 'The request could not be completed.'): void {
    const problem = error instanceof HttpErrorResponse &&
      typeof error.error === 'object' && error.error !== null ? error.error : null;
    const code = typeof problem?.code === 'string' && problem.code.length > 0 && problem.code.length <= 200
      ? problem.code : networkCode;
    const values = Array.isArray(problem?.messageArgs) &&
      problem.messageArgs.every((value: unknown) => typeof value === 'string' && value.length <= 320)
      ? problem.messageArgs as string[] : [];
    const safeFallback = code.startsWith('identity_demo.') ? missingMessage : apiProblemMessage(error, fallback);
    this.showCode(code, values, safeFallback);
  }

  showCode(code: string, values: readonly string[] = [], fallback = missingMessage): void {
    this.http.post<ApiResponse<ErrorCatalogMessage>>('/api/error-catalog/v1/error-messages/get-one',
      { code, values }).subscribe({
      next: response => {
        const message = response.data;
        if (message?.code === code && typeof message.title === 'string' && typeof message.detail === 'string') {
          void this.alerts.showError(message.title, `${message.detail}\n${code}`);
        } else {
          void this.alerts.showError(fallback, `${code}: ${fallback}`);
        }
      },
      error: () => { void this.alerts.showError(fallback, `${code}: ${fallback}`); }
    });
  }
}
