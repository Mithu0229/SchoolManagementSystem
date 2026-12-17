import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { MoneyReceiptResponse } from '../../services/bill-master.service';

@Component({
  selector: 'app-money-receipt-dialog',
  standalone: true,
  imports: [CommonModule, ButtonModule, DialogModule],
  templateUrl: './money-receipt-dialog.component.html',
  styleUrl: './money-receipt-dialog.component.scss',
})
export class MoneyReceiptDialogComponent {
  @Input() visible: boolean = false;
  @Input() receipt: MoneyReceiptResponse | null = null;
  @Output() visibleChange = new EventEmitter<boolean>();

  hideDialog() {
    this.visible = false;
    this.visibleChange.emit(false);
  }

  onVisibleChange(val: boolean) {
    this.visible = val;
    this.visibleChange.emit(val);
  }

  printReceipt() {
    const printContent = document.getElementById('history-print-section');
    if (!printContent) return;

    const iframe = document.createElement('iframe');
    iframe.style.position = 'fixed';
    iframe.style.right = '0';
    iframe.style.bottom = '0';
    iframe.style.width = '0';
    iframe.style.height = '0';
    iframe.style.border = '0';
    document.body.appendChild(iframe);

    const doc = iframe.contentWindow?.document;
    if (!doc) return;

    let stylesHtml = '';
    const styleSheets = document.querySelectorAll('link[rel="stylesheet"], style');
    styleSheets.forEach((s) => {
      stylesHtml += s.outerHTML;
    });

    doc.open();
    doc.write(`
      <!DOCTYPE html>
      <html>
        <head>
          <base href="${document.baseURI}">
          <title>Money Receipt - ${this.receipt?.studentName || 'Student'}</title>
          ${stylesHtml}
          <style>
            @page {
              size: A4 portrait;
              margin: 8mm 10mm;
            }
            body {
              background: #ffffff !important;
              color: #0f172a !important;
              margin: 0 !important;
              padding: 0 !important;
              font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif !important;
            }
            #history-print-section {
              width: 100% !important;
              padding: 0 !important;
              margin: 0 !important;
              background: #ffffff !important;
            }
            .receipt-part {
              page-break-inside: avoid;
            }
            .receipt-divider {
              page-break-after: avoid;
            }
          </style>
        </head>
        <body>
          <div id="history-print-section">
            ${printContent.innerHTML}
          </div>
        </body>
      </html>
    `);
    doc.close();

    const images = Array.from(doc.images);
    const imagesLoaded = Promise.all(
      images.map((img) =>
        img.complete
          ? Promise.resolve()
          : new Promise<void>((resolve) => {
              img.onload = () => resolve();
              img.onerror = () => resolve();
            })
      )
    );

    imagesLoaded.then(() => {
      setTimeout(() => {
        iframe.contentWindow?.focus();
        iframe.contentWindow?.print();
        setTimeout(() => {
          document.body.removeChild(iframe);
        }, 1000);
      }, 250);
    });
  }
}
