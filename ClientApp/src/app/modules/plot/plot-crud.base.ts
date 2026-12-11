import { Directive, ViewChild, inject } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { ConfirmationService, MessageService } from 'primeng/api';
import { EMPTY_GUID } from '../../core/constents';
import { TableComponent } from '../../shared/components/table/table.component';
import { TableColumn, TableConfig } from '../../shared/components/table/table.interface';
import { PlotResource, PlotService, apiError } from './plot.service';
import { apiFailed } from '../../core/utils/api-failed';

/** List + dialog behaviour shared by the four Plot maintenance screens. */
@Directive()
export abstract class PlotCrudScreen<T extends { id: string }> {
  @ViewChild(TableComponent) table!: TableComponent;

  protected fb = inject(FormBuilder);
  protected plotService = inject(PlotService);
  protected messages = inject(MessageService);
  private confirmation = inject(ConfirmationService);

  protected abstract readonly resource: PlotResource;
  abstract form: FormGroup;

  dialog = false;
  isEdit = false;
  submitted = false;
  saving = false;

  protected tableConfig(createButtonLabel: string, emptyMessage: string): TableConfig {
    return {
      pageSize: 10,
      pageSizeOptions: [5, 10, 25],
      showSearch: true,
      searchPlaceholder: 'Search here',
      emptyMessage,
      showCreateButton: true,
      showCheckboxColumn: false,
      createButtonLabel,
    };
  }

  protected actionColumn(): TableColumn {
    return {
      isActionColumn: true,
      field: 'Actions',
      header: 'Actions',
      actions: [
        { label: 'Edit', icon: 'pi pi-pencil', callback: (row: T) => this.edit(row), visible: () => true },
        { label: 'Delete', icon: 'pi pi-trash', styleClass: 'p-button-danger', callback: (row: T) => this.remove(row), visible: () => true },
      ],
    };
  }

  protected abstract newValue(): object;
  protected abstract describe(row: T): string;

  /** Row → form value. Screens with date fields trim the time part here. */
  protected toForm(row: T): object {
    return row;
  }

  openNew(): void {
    this.form.reset(this.newValue());
    this.open(false);
  }

  edit(row: T): void {
    this.form.reset(this.toForm(row));
    this.open(true);
  }

  private open(isEdit: boolean): void {
    this.isEdit = isEdit;
    this.submitted = false;
    this.saving = false;
    this.dialog = true;
  }

  close(): void {
    this.dialog = false;
  }

  invalid(control: string): boolean {
    return this.submitted && !!this.form.get(control)?.invalid;
  }

  save(): void {
    this.submitted = true;
    if (this.form.invalid || this.saving) return;
    this.saving = true;

    const value = this.form.getRawValue();
    this.plotService.save(this.resource, { ...value, id: value.id || EMPTY_GUID }, this.isEdit).subscribe({
      next: (res: any) => {
        this.saving = false;
        if (apiFailed(res, this.messages)) return;
        this.messages.add({ severity: 'success', summary: 'Successful', detail: res.notificationMessage, life: 3000 });
        this.close();
        this.table.loadData();
      },
      error: (err) => {
        this.saving = false;
        this.messages.add({ severity: 'error', summary: 'Error', detail: apiError(err, 'Failed to save') });
      },
    });
  }

  remove(row: T): void {
    this.confirmation.confirm({
      message: `Are you sure you want to delete ${this.describe(row)}?`,
      header: 'Confirm',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.plotService.delete(this.resource, row.id).subscribe({
          next: (res: any) => {
            if (apiFailed(res, this.messages, 'The record was not deleted.')) return;
            this.messages.add({ severity: 'success', summary: 'Successful', detail: 'Deleted', life: 3000 });
            this.table.loadData();
          },
          error: (err) =>
            this.messages.add({ severity: 'error', summary: 'Error', detail: apiError(err, 'Failed to delete') }),
        });
      },
    });
  }
}
