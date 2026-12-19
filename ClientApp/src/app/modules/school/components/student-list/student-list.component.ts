import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule, TitleCasePipe, DecimalPipe } from '@angular/common';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { BillMasterService } from '../../services/bill-master.service';
import {
  StudentExcelService,
  StudentExcelImportResponse,
  StudentExcelRowError,
} from '../../services/student-excel.service';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { MessageService, MenuItem } from 'primeng/api';
import { environment } from '../../../../../environments/environment';
import { TableComponent } from '../../../../shared/components/table/table.component';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { CheckboxModule } from 'primeng/checkbox';
import { ToastModule } from 'primeng/toast';
import { MenuModule } from 'primeng/menu';
//import { ConfirmDialogModule } from 'primeng/confirmdialog';
import {
  TableColumn,
  TableConfig,
} from '../../../../shared/components/table/table.interface';
import { apiFailed } from '../../../../core/utils/api-failed';

@Component({
  selector: 'app-student-list',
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
    MenuModule,
    // ConfirmDialogModule,
  ],
  providers: [MessageService],
  templateUrl: './student-list.component.html',
  styleUrls: ['./student-list.component.scss'],
})
export class StudentListComponent implements OnInit {
  @ViewChild(TableComponent) tableComponent!: TableComponent;

  tableConfig: any = {
    editForm: true,
    deleteForm: false,
    exportButton: true,
    showExportButton: true,
    pdfButton: true,
    customFilters: [
      {
        field: 'IsActive',
        label: 'Status',
        options: [
          { label: 'Active', value: true },
          { label: 'Inactive', value: false },
        ],
        placeholder: 'All',
      },
    ],
  };

  columns: TableColumn[] = [
    { field: 'stdCID', header: 'Student Code' },
    { field: 'fullName', header: 'Name' },
    { field: 'studentPhone', header: 'Phone' },
    { field: 'studentEmail', header: 'Email' },
    { field: 'isActive', header: 'Active', dataType: 'boolean' },
  ];

  studentDialog: boolean = false;
  studentForm: FormGroup;
  submitted: boolean = false;

  reportDialog: boolean = false;
  currentReceipt: any = null;

  applicationPdfDialog: boolean = false;
  applicationPdfSafeUrl: SafeResourceUrl | null = null;
  applicationPdfBlobUrl: string | null = null;
  applicationPdfTitle: string = 'Student Application PDF';
  applicationPdfFileName: string = 'StudentApplication.pdf';
  loadingApplicationPdf: boolean = false;

  @ViewChild('fileUpload') fileUpload!: ElementRef<HTMLInputElement>;
  excelUploading: boolean = false;
  excelErrorDialog: boolean = false;
  excelErrors: StudentExcelRowError[] = [];
  excelUploadResult: StudentExcelImportResponse | null = null;
  exportingExcel: boolean = false;
  exportMenuItems: MenuItem[] = [];

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private messageService: MessageService,
    private billMasterService: BillMasterService,
    private excelService: StudentExcelService,
    private sanitizer: DomSanitizer,
  ) {
    this.studentForm = this.fb.group({
      studentId: [null, Validators.required],
      stdCID: [{ value: '', disabled: true }],
      fullName: [{ value: '', disabled: true }],
      isActive: [false],
      password: [''],
      sendSms: [false],
    });
  }

  ngOnInit(): void {
    this.exportMenuItems = [
      {
        label: 'Download Filtered Students',
        icon: 'pi pi-filter',
        command: () => this.downloadStudentsExcel(false),
      },
      {
        label: 'Download All Students',
        icon: 'pi pi-users',
        command: () => this.downloadStudentsExcel(true),
      },
    ];

    // We add the action columns manually so the app-table handles edit events correctly
    this.columns.push({
      // @ts-ignore
      isActionColumn: true,
      field: 'Actions',
      header: 'Actions',
      actions: [
        {
          label: 'Edit',
          icon: 'pi pi-pencil',
          callback: (row: any) => this.openEdit(row),
          visible: () => true,
        },
        // {
        //   label: 'Print Bill',
        //   icon: 'pi pi-print',
        //   callback: (row: any) => this.viewReport(row),
        //   visible: () => true,
        // },
        {
          label: 'Summary Report',
          icon: 'pi pi-file',
          callback: (row: any) => this.viewSummaryReport(row),
          visible: () => true,
        },
        {
          label: 'Application PDF',
          icon: 'pi pi-file-pdf',
          callback: (row: any) => this.viewApplicationPdf(row),
          visible: () => true,
        },
      ],
    } as any);
  }

  openEdit(student: any) {
    this.submitted = false;
    this.studentForm.patchValue({
      studentId: student.studentId,
      stdCID: student.stdCID,
      fullName: student.fullName,
      isActive: student.isActive,
      password: '',
      sendSms: false,
    });
    this.studentDialog = true;
  }

  hideDialog() {
    this.studentDialog = false;
    this.submitted = false;
  }

  saveStudent() {
    this.submitted = true;

    if (this.studentForm.invalid) {
      return;
    }

    const payload = {
      studentId: this.studentForm.get('studentId')?.value,
      isActive: this.studentForm.get('isActive')?.value,
      password: this.studentForm.get('password')?.value,
      sendSms: this.studentForm.get('sendSms')?.value,
    };

    this.http.put(`/StudentInfo/update-student-user`, payload).subscribe({
      next: (res: any) => {
        if (apiFailed(res, this.messageService)) return;
        this.messageService.add({
          severity: 'success',
          summary: 'Successful',
          detail: res.notificationMessage || 'Student User Updated',
          life: 3000,
        });
        this.studentDialog = false;
        if (this.tableComponent) {
          this.tableComponent.loadData();
        } else {
          window.location.reload();
        }
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to update student user',
          life: 3000,
        });
      },
    });
  }

  viewReport(student: any) {
    this.billMasterService
      .getStudentPaidBillReport(student.studentId)
      .subscribe({
        next: (res) => {
          if (res.isSuccess && res.data) {
            this.currentReceipt = res.data;
            this.reportDialog = true;
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'Error',
              detail: 'No paid bills found for this student',
            });
          }
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to load receipt',
          });
        },
      });
  }

  hideReportDialog() {
    this.reportDialog = false;
    this.currentReceipt = null;
  }

  summaryReportDialog: boolean = false;
  currentSummary: any = null;

  viewSummaryReport(student: any) {
    const payload = {
      search: student.stdCID,
      filters: [],
      page: 0,
      pageSize: 100,
    };

    // First get the list to find the last transaction date
    this.billMasterService.getStudentBillHistoryList(payload).subscribe({
      next: (listRes) => {
        let lastTxDate = 'N/A';
        if (
          listRes.isSuccess &&
          listRes.data &&
          listRes.data.items &&
          listRes.data.items.length > 0
        ) {
          const items = listRes.data.items;
          const withDates = items.filter((i: any) => i.transactionDate);
          if (withDates.length > 0) {
            withDates.sort(
              (a: any, b: any) =>
                new Date(b.transactionDate).getTime() -
                new Date(a.transactionDate).getTime(),
            );
            lastTxDate =
              withDates[0].formattedTransactionDate ||
              withDates[0].transactionDate;
          }
        }

        // Now get the summary
        this.billMasterService.getStudentBillHistorySummary(payload).subscribe({
          next: (summaryRes) => {
            if (summaryRes.isSuccess && summaryRes.data) {
              debugger;
              this.currentSummary = {
                studentName: student.fullName,
                stdCID: student.stdCID,
                phone: student.studentPhone || 'N/A',
                className: student.className || 'N/A',
                date: new Date().toLocaleDateString(),
                totalAmount: summaryRes.data.overallTotalAmount,
                totalPaid: summaryRes.data.overallTotalPaidAmount,
                totalDue: summaryRes.data.overallTotalDueAmount,
                totalPaidCash: summaryRes.data.overallTotalPaidCashAmount,
                totalPaidBkash: summaryRes.data.overallTotalPaidBkashAmount,
                lastTransactionDate: lastTxDate,
              };
              this.summaryReportDialog = true;
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'Error',
                detail: 'Could not load summary.',
              });
            }
          },
          error: () =>
            this.messageService.add({
              severity: 'error',
              summary: 'Error',
              detail: 'Could not load summary.',
            }),
        });
      },
      error: () =>
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Could not load bill history.',
        }),
    });
  }

  hideSummaryReportDialog() {
    this.summaryReportDialog = false;
    this.currentSummary = null;
  }

  printSummaryReport() {
    const printContent = document.getElementById('print-summary-section');
    if (printContent) {
      const originalContents = document.body.innerHTML;
      document.body.innerHTML = printContent.innerHTML;
      window.print();
      document.body.innerHTML = originalContents;
      window.location.reload();
    }
  }

  printReport() {
    const printContent = document.getElementById('print-section');
    if (printContent) {
      const originalContents = document.body.innerHTML;
      document.body.innerHTML = printContent.innerHTML;
      window.print();
      document.body.innerHTML = originalContents;
      window.location.reload();
    }
  }

  downloadSampleExcel() {
    this.excelService.downloadSample().subscribe({
      next: (response) => {
        let fileName = 'Student_Sample.xlsx';
        const contentDisposition = response.headers.get('content-disposition');
        if (contentDisposition) {
          const match = contentDisposition.match(/filename="?([^"]+)"?/);
          if (match && match[1]) {
            fileName = match[1];
          }
        }

        const blob = response.body;
        if (blob) {
          const url = window.URL.createObjectURL(blob);
          const a = document.createElement('a');
          a.href = url;
          a.download = fileName;
          document.body.appendChild(a);
          a.click();
          window.URL.revokeObjectURL(url);
          a.remove();
        }
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to download sample file',
        });
      },
    });
  }

  downloadStudentsExcel(exportAll: boolean = false) {
    this.exportingExcel = true;

    let search = '';
    let selectedIds: string[] = [];

    if (!exportAll && this.tableComponent) {
      search = this.tableComponent.currentState?.searchQuery || '';
      if (this.tableComponent.currentState?.selectedRows?.length) {
        selectedIds = this.tableComponent.currentState.selectedRows
          .map((r: any) => r.studentId || r.id)
          .filter(Boolean);
      }
    }

    const payload = {
      search: exportAll ? '' : search,
      studentIds: exportAll ? [] : selectedIds,
      exportAll: exportAll,
    };

    this.excelService.downloadStudentList(payload).subscribe({
      next: (response) => {
        this.exportingExcel = false;
        let fileName = exportAll ? 'All_Students.xlsx' : 'Students_Export.xlsx';
        const contentDisposition = response.headers.get('content-disposition');
        if (contentDisposition) {
          const match = contentDisposition.match(/filename="?([^"]+)"?/);
          if (match && match[1]) {
            fileName = match[1];
          }
        }

        const blob = response.body;
        if (blob) {
          const url = window.URL.createObjectURL(blob);
          const a = document.createElement('a');
          a.href = url;
          a.download = fileName;
          document.body.appendChild(a);
          a.click();
          window.URL.revokeObjectURL(url);
          a.remove();
        }

        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: exportAll
            ? 'All students Excel downloaded successfully'
            : 'Filtered students Excel downloaded successfully',
        });
      },
      error: () => {
        this.exportingExcel = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to download student list Excel file',
        });
      },
    });
  }

  triggerFileUpload() {
    if (this.fileUpload) {
      this.fileUpload.nativeElement.click();
    }
  }

  onFileSelected(event: any) {
    const file = event.target.files?.[0];
    if (!file) return;

    this.excelUploading = true;
    this.excelService.uploadStudents(file).subscribe({
      next: (res: any) => {
        this.excelUploading = false;
        if (this.fileUpload) this.fileUpload.nativeElement.value = '';

        if (res.isSuccess && res.data) {
          this.excelUploadResult = res.data;
          if (res.data.validationFailed || res.data.failedCount > 0) {
            this.excelErrors = res.data.errors || [];
            this.excelErrorDialog = true;
            this.messageService.add({
              severity: 'warn',
              summary: 'Upload Completed with Errors',
              detail: `Imported: ${res.data.importedCount}, Failed: ${res.data.failedCount}`,
            });
          } else {
            this.messageService.add({
              severity: 'success',
              summary: 'Success',
              detail: `Successfully imported ${res.data.importedCount} students.`,
            });
          }
          if (res.data.importedCount > 0 && this.tableComponent) {
            this.tableComponent.loadData();
          }
        } else {
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: res.message || 'Upload failed',
          });
        }
      },
      error: (err) => {
        this.excelUploading = false;
        if (this.fileUpload) this.fileUpload.nativeElement.value = '';
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'An error occurred during upload',
        });
      },
    });
  }

  closeExcelErrorDialog() {
    this.excelErrorDialog = false;
    this.excelErrors = [];
  }

  viewApplicationPdf(student: any) {
    if (!student?.studentId) return;

    this.loadingApplicationPdf = true;
    this.applicationPdfTitle = `Admission Application - ${student.fullName || student.stdCID || 'Student'}`;
    this.applicationPdfFileName = `StudentApplication_${student.stdCID || student.studentId}.pdf`;

    if (this.applicationPdfBlobUrl) {
      window.URL.revokeObjectURL(this.applicationPdfBlobUrl);
      this.applicationPdfBlobUrl = null;
    }
    this.applicationPdfSafeUrl = null;
    this.applicationPdfDialog = true;

    this.http
      .get(`/StudentInfo/get-student-application-pdf/${student.studentId}`, {
        responseType: 'blob',
      })
      .subscribe({
        next: (blob: Blob) => {
          this.loadingApplicationPdf = false;
          this.applicationPdfBlobUrl = window.URL.createObjectURL(blob);
          this.applicationPdfSafeUrl = this.sanitizer.bypassSecurityTrustResourceUrl(
            this.applicationPdfBlobUrl,
          );
        },
        error: () => {
          this.loadingApplicationPdf = false;
          this.applicationPdfDialog = false;
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to load student application PDF.',
          });
        },
      });
  }

  hideApplicationPdfDialog() {
    this.applicationPdfDialog = false;
    if (this.applicationPdfBlobUrl) {
      window.URL.revokeObjectURL(this.applicationPdfBlobUrl);
      this.applicationPdfBlobUrl = null;
    }
    this.applicationPdfSafeUrl = null;
  }

  printApplicationPdf() {
    const iframe = document.getElementById(
      'student-application-pdf-frame',
    ) as HTMLIFrameElement | null;
    if (iframe?.contentWindow) {
      iframe.contentWindow.focus();
      iframe.contentWindow.print();
    }
  }

  downloadApplicationPdf() {
    if (!this.applicationPdfBlobUrl) return;
    const a = document.createElement('a');
    a.href = this.applicationPdfBlobUrl;
    a.download = this.applicationPdfFileName;
    document.body.appendChild(a);
    a.click();
    a.remove();
  }
}
