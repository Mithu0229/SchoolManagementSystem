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
import { PlotItem } from '../plot.models';

@Component({
  selector: 'app-plot-plot-setup',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TableComponent, ButtonModule, CheckboxModule, ConfirmDialogModule, DialogModule, ToastModule],
  providers: [MessageService, ConfirmationService],
  templateUrl: './plot-setup.component.html',
})
export class PlotSetupComponent extends PlotCrudScreen<PlotItem> {
  protected readonly resource = 'Plot';

  config = this.tableConfig('Add Plot', 'No plots found');
  columns: TableColumn[] = [
    { field: 'projectName', header: 'Project' },
    { field: 'blockName', header: 'Block' },
    { field: 'plotNo', header: 'Plot No' },
    { field: 'katha', header: 'Katha' },
    { field: 'ratePerKatha', header: 'Rate / Katha' },
    { field: 'status', header: 'Booking' },
    { field: 'isActive', header: 'Status', dataType: 'boolean' },
    this.actionColumn(),
  ];

  form = this.fb.group({
    id: [''],
    projectName: ['', Validators.required],
    blockName: [null as string | null],
    plotNo: ['', Validators.required],
    katha: [null as number | null, [Validators.required, Validators.min(0.01)]],
    ratePerKatha: [null as number | null, [Validators.required, Validators.min(0.01)]],
    isActive: [true],
  });

  protected newValue() {
    return { isActive: true };
  }

  protected describe(row: PlotItem) {
    return `plot ${row.plotNo} of ${row.projectName}`;
  }
}
