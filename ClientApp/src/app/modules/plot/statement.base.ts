import { Directive, OnInit, inject } from '@angular/core';
import { MessageService } from 'primeng/api';
import { Subscription } from 'rxjs';
import { BookingOption, PlotStatement } from './plot.models';
import { PlotService, apiError } from './plot.service';

/** Pick a booking, load its statement, print it. */
@Directive()
export abstract class PlotStatementScreen implements OnInit {
  private plotService = inject(PlotService);
  private messages = inject(MessageService);
  private request?: Subscription;

  bookings: BookingOption[] = [];
  bookingId: string | null = null;
  statement: PlotStatement | null = null;
  loading = false;

  ngOnInit(): void {
    this.plotService.bookingOptions().subscribe((bookings) => (this.bookings = bookings));
  }

  load(): void {
    // Drop an earlier request so a slow answer cannot show another customer's figures.
    this.request?.unsubscribe();
    this.statement = null;
    this.loading = !!this.bookingId;
    if (!this.bookingId) return;
    this.request = this.plotService.statement(this.bookingId).subscribe({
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
