import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { MoneyReceiptResponse } from '../../services/bill-master.service';

@Component({
  selector: 'app-simple-money-receipt-dialog',
  standalone: true,
  imports: [CommonModule, ButtonModule, DialogModule],
  templateUrl: './simple-money-receipt-dialog.component.html',
  styleUrl: './simple-money-receipt-dialog.component.scss',
})
export class SimpleMoneyReceiptDialogComponent {
  @Input() visible: boolean = false;
  @Input() receipt: MoneyReceiptResponse | null = null;
  @Output() visibleChange = new EventEmitter<boolean>();

  /** Amount received on this receipt (falls back to billed amount when nothing is recorded). */
  get paidAmount(): number {
    const r = this.receipt;
    if (!r) return 0;
    return r.totalPaidAmount > 0 ? r.totalPaidAmount : r.totalBilledAmount || r.totalAmount || 0;
  }

  /** Receipt date without the time part, e.g. "20 Dec 2026". */
  get receiptDate(): string {
    return (this.receipt?.date || '').split(',')[0].trim();
  }

  /** "Thirty Two Thousand Taka Only" */
  get amountInWords(): string {
    const words = (this.receipt?.inword || '').replace(/\s+/g, ' ').trim();
    if (!words) return '';
    const titled = words.replace(/\b\w/g, (c) => c.toUpperCase());
    return /\bonly$/i.test(titled) ? titled : `${titled} Only`;
  }

  private get nonCashRows() {
    return (this.receipt?.paymentRows || []).filter((p) => p.paymentMethod !== 'Cash');
  }

  get isCashOnly(): boolean {
    return this.nonCashRows.length === 0;
  }

  /** Cheque / transfer numbers of bank and bKash payments. */
  get transferNo(): string {
    return this.uniqueJoin(this.nonCashRows.map((p) => p.trxNoOrVoucher));
  }

  /** Bank (or bKash) the payment was drawn on. */
  get drawnOn(): string {
    return this.uniqueJoin(this.nonCashRows.map((p) => p.accountOrBank));
  }

  /** Billed amount per fee head, summed across all months on the receipt. */
  get feeHeadSummary(): { name: string; amount: number }[] {
    const totals = new Map<string, number>();
    for (const d of this.receipt?.details || []) {
      const name = this.toTitle(d.accountHead || 'Others');
      totals.set(name, (totals.get(name) || 0) + (d.amount || 0));
    }
    return Array.from(totals, ([name, amount]) => ({ name, amount }));
  }

  /** 32000 -> "32,000/=" (Bangladeshi digit grouping). */
  formatTaka(value: number): string {
    const formatted = new Intl.NumberFormat('en-IN', {
      minimumFractionDigits: 0,
      maximumFractionDigits: 2,
    }).format(value || 0);
    return `${formatted}/=`;
  }

  private uniqueJoin(values: string[]): string {
    return Array.from(new Set(values.map((v) => (v || '').trim()).filter(Boolean))).join(', ');
  }

  private toTitle(value: string): string {
    return value.toLowerCase().replace(/\b\w/g, (c) => c.toUpperCase());
  }

  hideDialog() {
    this.visible = false;
    this.visibleChange.emit(false);
  }

  onVisibleChange(val: boolean) {
    this.visible = val;
    this.visibleChange.emit(val);
  }

  printReceipt() {
    const printContent = document.getElementById('simple-mr-print-section');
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
            #simple-mr-print-section {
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
          <div id="simple-mr-print-section">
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
