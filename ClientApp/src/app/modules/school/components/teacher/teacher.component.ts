import { Component, OnInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Teacher, TeacherService } from '../../services/teacher.service';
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
import { apiFailed } from '../../../../core/utils/api-failed';

@Component({
  selector: 'app-teacher',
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
    ConfirmDialogModule
  ],
  providers: [MessageService, ConfirmationService],
  templateUrl: './teacher.component.html',
  styleUrl: './teacher.component.scss'
})
export class TeacherComponent implements OnInit {
  @ViewChild(TableComponent) tableComponent!: TableComponent;

  teachers: Teacher[] = [];
  teacherDialog: boolean = false;
  teacherForm: FormGroup;
  isEditMode: boolean = false;
  submitted: boolean = false;

  columns: TableColumn[] = [];
  tableConfig!: TableConfig;

  private fb = inject(FormBuilder);
  private teacherService = inject(TeacherService);
  private messageService = inject(MessageService);
  private confirmationService = inject(ConfirmationService);

  constructor() {
    this.teacherForm = this.fb.group({
      id: [''],
      name: ['', Validators.required],
      contactNumber: ['', Validators.required],
      address: [''],
      isActive: [true]
    });
  }

  ngOnInit() {
    this.initializeColumns();
    this.initializeTableConfig();
  }

  initializeColumns(): void {
    this.columns = [
      { field: 'name', header: 'Name', sortable: true },
      { field: 'contactNumber', header: 'Contact Number', sortable: true },
      { field: 'address', header: 'Address', sortable: true },
      { field: 'isActive', header: 'Status', sortable: true, dataType: 'boolean' }
    ];

    this.columns.push({
      isActionColumn: true,
      field: 'Actions',
      header: 'Actions',
      actions: [
        {
          label: 'Edit',
          icon: 'pi pi-pencil',
          callback: (row) => this.editTeacher(row),
          visible: () => true,
        },
        {
          label: 'Delete',
          icon: 'pi pi-trash',
          styleClass: 'p-button-danger',
          callback: (row) => this.deleteTeacher(row),
          visible: () => true,
        }
      ],
    });
  }

  initializeTableConfig(): void {
    this.tableConfig = {
      pageSize: 10,
      pageSizeOptions: [5, 10, 25],
      showSearch: true,
      searchPlaceholder: 'Search here',
      emptyMessage: 'No teachers found',
      showCreateButton: true,
      showCheckboxColumn: false,
      createButtonLabel: 'Add Teacher',
    };
  }

  openNew() {
    this.teacherForm.reset({ isActive: true });
    this.isEditMode = false;
    this.submitted = false;
    this.teacherDialog = true;
  }

  editTeacher(teacher: Teacher) {
    this.teacherForm.patchValue({
      ...teacher
    });
    this.isEditMode = true;
    this.submitted = false;
    this.teacherDialog = true;
  }

  deleteTeacher(teacher: Teacher) {
    this.confirmationService.confirm({
      message: 'Are you sure you want to delete ' + teacher.name + '?',
      header: 'Confirm',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        if (teacher.id) {
          this.teacherService.deleteTeacher(teacher.id).subscribe({
            next: (res: any) => {
              if (apiFailed(res, this.messageService, 'The record was not deleted.')) return;
              this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'Teacher Deleted', life: 3000 });
              this.tableComponent.loadData();
            },
            error: () => {
              this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to delete teacher' });
            }
          });
        }
      }
    });
  }

  hideDialog() {
    this.teacherDialog = false;
    this.submitted = false;
  }

  saveTeacher() {
    this.submitted = true;

    if (this.teacherForm.invalid) {
      return;
    }

    const formValue = this.teacherForm.value;
    const payload: Teacher = {
      ...formValue,
      id: formValue.id || EMPTY_GUID
    };

    if (this.isEditMode) {
      this.teacherService.updateTeacher(payload).subscribe({
        next: (res: any) => {
          if (apiFailed(res, this.messageService)) return;
          this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'Teacher Updated', life: 3000 });
          this.tableComponent.loadData();
          this.hideDialog();
        },
        error: () => {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to update teacher' });
        }
      });
    } else {
      this.teacherService.createTeacher(payload).subscribe({
        next: (res: any) => {
          if (apiFailed(res, this.messageService)) return;
          this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'Teacher Created', life: 3000 });
          this.tableComponent.loadData();
          this.hideDialog();
        },
        error: () => {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to create teacher' });
        }
      });
    }
  }
}
