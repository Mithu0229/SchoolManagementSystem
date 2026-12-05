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
import { PlotBooking, PlotOption } from '../plot.models';

@Component({
  selector: 'app-plot-plot-booking',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TableComponent, ButtonModule, CheckboxModule, ConfirmDialogModule, DialogModule, ToastModule],
  providers: [MessageService, ConfirmationService],
  templateUrl: './plot-booking.component.html',
})
export class PlotBookingComponent extends PlotCrudScreen<PlotBooking> {
  protected readonly resource = 'PlotBooking';

  plots: PlotOption[] = [];
  schemeNote = '';

  config = this.tableConfig('Add Booking', 'No bookings found');
  columns: TableColumn[] = [
    { field: 'ercId', header: 'ERC ID' },
    { field: 'customerName', header: 'Customer' },
    { field: 'mobile', header: 'Mobile' },
    { field: 'plotName', header: 'Plot' },
    { field: 'saleDate', header: 'Sale Date', dataType: 'date' },
    { field: 'katha', header: 'Katha' },
    { field: 'totalValue', header: 'Total Value' },
    this.actionColumn(),
  ];

  form = this.fb.group({
    id: [''],
    ercId: ['', Validators.required],
    customerName: ['', Validators.required],
    mobile: [null as string | null],
    address: [null as string | null],
    plotId: ['', Validators.required],
    saleDate: ['', Validators.required],
    katha: [null as number | null, [Validators.required, Validators.min(0.01)]],
    ratePerKatha: [null as number | null, [Validators.required, Validators.min(0.01)]],
    bookingMoneyPerKatha: [null as number | null, [Validators.required, Validators.min(0)]],
    downPaymentPercent: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
    installmentMonths: [null as number | null, [Validators.required, Validators.min(1)]],
    surchargePercent: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
    extraYears: [null as number | null, [Validators.required, Validators.min(0)]],
    isActive: [true],
  });

  /** Same arithmetic as the workbook, shown while typing. The server recalculates the statement. */
  get preview() {
    const v = this.form.getRawValue();
    const katha = Number(v.katha) || 0;
    const total = katha * (Number(v.ratePerKatha) || 0);
    const booking = katha * (Number(v.bookingMoneyPerKatha) || 0);
    const downPayment = (total * (Number(v.downPaymentPercent) || 0)) / 100;
    const months = Number(v.installmentMonths) || 0;
    return { total, booking, downPayment, perInstallment: months ? (total - booking - downPayment) / months : 0 };
  }

  protected newValue() {
    return { isActive: true, plotId: '' };
  }

  protected override toForm(row: PlotBooking) {
    return { ...row, saleDate: row.saleDate.slice(0, 10) };
  }

  protected describe(row: PlotBooking) {
    return `booking ${row.ercId}`;
  }

  override openNew(): void {
    super.openNew();
    this.schemeNote = '';
    this.loadPlots();
  }

  override edit(row: PlotBooking): void {
    super.edit(row);
    this.schemeNote = '';
    this.loadPlots(row.plotId);
  }

  private loadPlots(includeId?: string): void {
    this.plots = [];
    this.plotService.plotOptions(includeId).subscribe((plots) => (this.plots = plots));
  }

  onPlotChange(): void {
    const plot = this.plots.find((p) => p.id === this.form.value.plotId);
    if (plot) this.form.patchValue({ katha: plot.katha, ratePerKatha: plot.ratePerKatha });
  }

  /** Copies the terms of the scheme covering the sale date; they stay editable. */
  onSaleDateChange(): void {
    const saleDate = this.form.value.saleDate;
    this.schemeNote = '';
    if (!saleDate) return;
    this.plotService.resolveScheme(saleDate).subscribe((scheme) => {
      if (this.form.value.saleDate !== saleDate) return;
      if (!scheme) {
        this.schemeNote = 'No active payment scheme covers this date. Check the terms below.';
        return;
      }
      this.schemeNote = `Terms taken from scheme: ${scheme.schemeName}`;
      this.form.patchValue({
        bookingMoneyPerKatha: scheme.bookingMoneyPerKatha,
        downPaymentPercent: scheme.downPaymentPercent,
        installmentMonths: scheme.installmentMonths,
        surchargePercent: scheme.surchargePercent,
        extraYears: scheme.extraYears,
      });
    });
  }
}
