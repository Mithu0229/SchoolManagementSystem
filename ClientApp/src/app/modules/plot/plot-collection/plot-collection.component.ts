import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, Validators } from '@angular/forms';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { DialogModule } from 'primeng/dialog';
import { ToastModule } from 'primeng/toast';
import { TableComponent } from '../../../shared/components/table/table.component';
import { TableColumn } from '../../../shared/components/table/table.interface';
import { PlotCrudScreen } from '../plot-crud.base';
import { SelectModule } from 'primeng/select';
import { BookingOption, PlotReceipt } from '../plot.models';

@Component({
  selector: 'app-plot-plot-collection',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TableComponent, ButtonModule, CheckboxModule, ConfirmDialogModule, DialogModule, ToastModule, SelectModule],
  providers: [MessageService, ConfirmationService],
  templateUrl: './plot-collection.component.html',
})
export class PlotCollectionComponent extends PlotCrudScreen<PlotReceipt> {
  protected readonly resource = 'PlotCollection';

  bookings: BookingOption[] = [];
  paymentModes = ['Cash', 'Bank', 'Cheque', 'Mobile Banking'];

  config = this.tableConfig('Add Receipt', 'No money receipts found');
  columns: TableColumn[] = [
    { field: 'receiptNo', header: 'Receipt No' },
    { field: 'receiptDate', header: 'Date', dataType: 'date' },
    { field: 'ercId', header: 'ERC ID' },
    { field: 'customerName', header: 'Customer' },
    { field: 'amount', header: 'Amount' },
    { field: 'paymentMode', header: 'Mode' },
    { field: 'remarks', header: 'Remarks' },
    this.actionColumn(),
  ];

  form = this.fb.group({
    id: [''],
    plotBookingId: ['', Validators.required],
    receiptNo: ['', Validators.required],
    receiptDate: ['', Validators.required],
    amount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    paymentMode: ['Cash' as string | null],
    remarks: [null as string | null],
    isActive: [true],
  });

  protected newValue() {
    return { isActive: true, paymentMode: 'Cash' };
  }

  protected override toForm(row: PlotReceipt) {
    return { ...row, receiptDate: row.receiptDate.slice(0, 10) };
  }

  protected describe(row: PlotReceipt) {
    return `receipt ${row.receiptNo}`;
  }

  override openNew(): void {
    super.openNew();
    this.loadBookings();
  }

  override edit(row: PlotReceipt): void {
    super.edit(row);
    this.loadBookings();
  }

  private loadBookings(): void {
    this.plotService.bookingOptions().subscribe((bookings) => (this.bookings = bookings));
  }
}
