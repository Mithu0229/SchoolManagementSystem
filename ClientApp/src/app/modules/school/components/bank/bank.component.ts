import { Component, OnInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Bank, BankService } from '../../services/bank.service';
import { TableComponent } from '../../../../shared/components/table/table.component';
import { TableColumn, TableConfig } from '../../../../shared/components/table/table.interface';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { CheckboxModule } from 'primeng/checkbox';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { MessageService, ConfirmationService } from 'primeng/api';
import { EMPTY_GUID } from '../../../../core/constents';

@Component({
  selector: 'app-bank',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TableComponent,
    ButtonModule,
    DialogModule,
    InputTextModule,
    CheckboxModule,
    ToastModule,
    ConfirmDialogModule,
  ],
  providers: [MessageService, ConfirmationService],
  templateUrl: './bank.component.html',
  styleUrl: './bank.component.scss',
})
export class BankComponent implements OnInit {
  @ViewChild(TableComponent) tableComponent!: TableComponent;

  banks: Bank[] = [];
  bankDialog: boolean = false;
  bankForm: FormGroup;
  isEditMode: boolean = false;
  submitted: boolean = false;

  columns: TableColumn[] = [];
  tableConfig!: TableConfig;

  private fb = inject(FormBuilder);
  private bankService = inject(BankService);
  private messageService = inject(MessageService);
  private confirmationService = inject(ConfirmationService);

  constructor() {
    this.bankForm = this.fb.group({
      id: [''],
      bankName: ['', Validators.required],
      branchName: [''],
      accountNo: [''],
      accountName: [''],
      routingNo: [''],
      isActive: [true],
    });
  }

  ngOnInit() {
    this.initializeColumns();
    this.initializeTableConfig();
  }

  initializeColumns(): void {
    this.columns = [
      { field: 'bankName', header: 'Bank Name', sortable: true },
      { field: 'branchName', header: 'Branch Name', sortable: true },
      { field: 'accountNo', header: 'Account No', sortable: true },
      { field: 'accountName', header: 'Account Name', sortable: true },
      { field: 'routingNo', header: 'Routing No', sortable: true },
      { field: 'isActive', header: 'Status', sortable: true, dataType: 'boolean' },
    ];

    this.columns.push({
      isActionColumn: true,
      field: 'Actions',
      header: 'Actions',
      actions: [
        {
          label: 'Edit',
          icon: 'pi pi-pencil',
          callback: (row) => this.editBank(row),
          visible: () => true,
        },
        {
          label: 'Delete',
          icon: 'pi pi-trash',
          styleClass: 'p-button-danger',
          callback: (row) => this.deleteBank(row),
          visible: () => true,
        },
      ],
    });
  }

  initializeTableConfig(): void {
    this.tableConfig = {
      pageSize: 10,
      pageSizeOptions: [5, 10, 25],
      showSearch: true,
      searchPlaceholder: 'Search here',
      emptyMessage: 'No banks found',
      showCreateButton: true,
      showCheckboxColumn: false,
      createButtonLabel: 'Add Bank',
    };
  }

  openNew() {
    this.bankForm.reset({ isActive: true });
    this.isEditMode = false;
    this.submitted = false;
    this.bankDialog = true;
  }

  editBank(bank: Bank) {
    this.bankForm.patchValue({
      ...bank,
    });
    this.isEditMode = true;
    this.submitted = false;
    this.bankDialog = true;
  }

  deleteBank(bank: Bank) {
    this.confirmationService.confirm({
      message: 'Are you sure you want to delete ' + bank.bankName + '?',
      header: 'Confirm',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        if (bank.id) {
          this.bankService.deleteBank(bank.id).subscribe({
            next: () => {
              this.messageService.add({
                severity: 'success',
                summary: 'Successful',
                detail: 'Bank Deleted',
                life: 3000,
              });
              this.tableComponent.loadData();
            },
            error: () => {
              this.messageService.add({
                severity: 'error',
                summary: 'Error',
                detail: 'Failed to delete bank',
              });
            },
          });
        }
      },
    });
  }

  hideDialog() {
    this.bankDialog = false;
    this.submitted = false;
  }

  saveBank() {
    this.submitted = true;

    if (this.bankForm.invalid) {
      return;
    }

    const formValue = this.bankForm.value;
    const payload: Bank = {
      ...formValue,
      id: formValue.id || EMPTY_GUID,
    };

    if (this.isEditMode) {
      this.bankService.updateBank(payload).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Successful',
            detail: 'Bank Updated',
            life: 3000,
          });
          this.tableComponent.loadData();
          this.hideDialog();
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to update bank',
          });
        },
      });
    } else {
      this.bankService.createBank(payload).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Successful',
            detail: 'Bank Created',
            life: 3000,
          });
          this.tableComponent.loadData();
          this.hideDialog();
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to create bank',
          });
        },
      });
    }
  }
}
