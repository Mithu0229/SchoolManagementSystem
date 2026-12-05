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
import { PaymentScheme } from '../plot.models';

@Component({
  selector: 'app-plot-payment-scheme',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TableComponent, ButtonModule, CheckboxModule, ConfirmDialogModule, DialogModule, ToastModule],
  providers: [MessageService, ConfirmationService],
  templateUrl: './payment-scheme.component.html',
})
export class PaymentSchemeComponent extends PlotCrudScreen<PaymentScheme> {
  protected readonly resource = 'PlotPaymentScheme';

  config = this.tableConfig('Add Scheme', 'No payment schemes found');
  columns: TableColumn[] = [
    { field: 'schemeName', header: 'Scheme' },
    { field: 'effectiveFrom', header: 'From', dataType: 'date' },
    { field: 'effectiveTo', header: 'To', dataType: 'date' },
    { field: 'bookingMoneyPerKatha', header: 'Booking / Katha' },
    { field: 'downPaymentPercent', header: 'Down Payment %' },
    { field: 'installmentMonths', header: 'Installments' },
    { field: 'surchargePercent', header: 'Surcharge %' },
    { field: 'isActive', header: 'Status', dataType: 'boolean' },
    this.actionColumn(),
  ];

  form = this.fb.group({
    id: [''],
    schemeName: ['', Validators.required],
    effectiveFrom: ['', Validators.required],
    effectiveTo: [null as string | null],
    bookingMoneyPerKatha: [null as number | null, [Validators.required, Validators.min(0)]],
    downPaymentPercent: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
    installmentMonths: [36, [Validators.required, Validators.min(1)]],
    surchargePercent: [25, [Validators.required, Validators.min(0), Validators.max(100)]],
    extraYears: [2, [Validators.required, Validators.min(0)]],
    isActive: [true],
  });

  protected newValue() {
    return { installmentMonths: 36, surchargePercent: 25, extraYears: 2, isActive: true };
  }

  protected override toForm(row: PaymentScheme) {
    return {
      ...row,
      effectiveFrom: row.effectiveFrom.slice(0, 10),
      effectiveTo: row.effectiveTo?.slice(0, 10) ?? null,
    };
  }

  protected describe(row: PaymentScheme) {
    return row.schemeName;
  }

  override save(): void {
    // An emptied date input yields '', which the API cannot read as a nullable date.
    if (!this.form.value.effectiveTo) this.form.patchValue({ effectiveTo: null });
    super.save();
  }
}
