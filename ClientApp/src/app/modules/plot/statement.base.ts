import { Directive, OnInit, inject } from '@angular/core';
import { MessageService } from 'primeng/api';
import { Subscription } from 'rxjs';
import { BookingOption, PlotStatement } from './plot.models';
import { PlotService, apiError } from './plot.service';

/** Pick an ERP customer, load its statement from the ERP_ tables, print it. */
@Directive()
export abstract class PlotStatementScreen implements OnInit {
  private plotService = inject(PlotService);
  private messages = inject(MessageService);
  private request?: Subscription;

  bookings: BookingOption[] = [];
  bookingId: string | null = null;
  statement: PlotStatement | null = null;
  loading = false;
  syncing = false;

  ngOnInit(): void {
    this.loadBookings();
  }

  private loadBookings(): void {
    this.plotService.erpCustomerOptions().subscribe((bookings) => (this.bookings = bookings));
  }

  /** Pull the latest plot sales and receipts from the ERP, then refresh what is on screen. */
  syncFromErp(): void {
    this.syncing = true;
    this.plotService.syncFromErp().subscribe({
      next: (res) => {
        this.syncing = false;
        const skipped: string[] = (res.data as any)?.skipped ?? [];
        this.messages.add({ severity: 'success', summary: 'ERP Sync', detail: res.notificationMessage || 'Done', life: 8000 });
        if (skipped.length) {
          this.messages.add({ severity: 'warn', summary: `${skipped.length} skipped`, detail: skipped.slice(0, 5).join('\n'), sticky: true });
        }
        this.loadBookings();
        if (this.bookingId) this.load();
      },
      error: (err) => {
        this.syncing = false;
        this.messages.add({ severity: 'error', summary: 'ERP Sync', detail: apiError(err, 'ERP sync failed') });
      },
    });
  }

  load(): void {
    // Drop an earlier request so a slow answer cannot show another customer's figures.
    this.request?.unsubscribe();
    this.statement = null;
    this.loading = !!this.bookingId;
    if (!this.bookingId) return;
    this.request = this.plotService.erpStatement(this.bookingId).subscribe({
      next: (statement) => {
        this.statement = statement;
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        this.messages.add({ severity: 'error', summary: 'Error', detail: apiError(err, 'Failed to load') });
      },
    });
  }

  print(): void {
    window.print();
  }
}
