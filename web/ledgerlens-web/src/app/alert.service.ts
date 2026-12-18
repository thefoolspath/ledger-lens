import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AlertService {
  async showError(title: string, detail: string): Promise<void> {
    const { default: Swal } = await import('sweetalert2/dist/sweetalert2.esm.all.js');
    await Swal.fire({
      icon: 'error',
      titleText: title,
      text: detail,
      confirmButtonText: 'OK',
      heightAuto: false
    });
  }
}
