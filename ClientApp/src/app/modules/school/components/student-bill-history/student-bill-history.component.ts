import { Component, OnInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import {
  BillMasterService,
  StudentBillHistoryResponse,
  StudentBillHistorySummaryResponse,
  MoneyReceiptResponse,
} from '../../services/bill-master.service';
import { TableComponent } from '../../../../shared/components/table/table.component';
import {
  TableColumn,
  TableConfig,
} from '../../../../shared/components/table/table.interface';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { DialogModule } from 'primeng/dialog';
import { ToastModule } from 'primeng/toast';
import { TagModule } from 'primeng/tag';
import { TooltipModule } from 'primeng/tooltip';
import { MessageService } from 'primeng/api';
import { MoneyReceiptDialogComponent } from '../money-receipt-dialog/money-receipt-dialog.component';
import { SimpleMoneyReceiptDialogComponent } from '../simple-money-receipt-dialog/simple-money-receipt-dialog.component';

@Component({
  selector: 'app-student-bill-history',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    TableComponent,
    ButtonModule,
    InputTextModule,
    DropdownModule,
    CalendarModule,
    DialogModule,
    ToastModule,
    TagModule,
    TooltipModule,
    MoneyReceiptDialogComponent,
    SimpleMoneyReceiptDialogComponent,
  ],
  providers: [MessageService],
  templateUrl: './student-bill-history.component.html',
  styleUrl: './student-bill-history.component.scss',
})
export class StudentBillHistoryComponent implements OnInit {
  @ViewChild(TableComponent) tableComponent!: TableComponent;

  apiUrl = '/BillMaster/get-student-bill-history-list';
  columns: TableColumn[] = [];
  tableConfig!: TableConfig;

  // KPI Summary
  summary: StudentBillHistorySummaryResponse = {
    totalBillsCount: 0,
    overallTotalAmount: 0,
    overallTotalPaidAmount: 0,
    overallTotalDueAmount: 0,
    overallTotalPaidCashAmount: 0,
    overallTotalPaidBkashAmount: 0,
  };
  isLoadingSummary = false;

  // Filter Form
  filterForm!: FormGroup;

  // Filter options
  months = [
    { label: 'All Months', value: null },
    { label: 'January', value: 1 },
    { label: 'February', value: 2 },
    { label: 'March', value: 3 },
    { label: 'April', value: 4 },
    { label: 'May', value: 5 },
    { label: 'June', value: 6 },
    { label: 'July', value: 7 },
    { label: 'August', value: 8 },
    { label: 'September', value: 9 },
    { label: 'October', value: 10 },
    { label: 'November', value: 11 },
    { label: 'December', value: 12 },
  ];

  years: { label: string; value: number | null }[] = [];

  statusOptions = [
    { label: 'All Statuses', value: null },
    { label: 'Fully Paid', value: 'paid' },
    { label: 'Partially Paid', value: 'partial' },
    { label: 'Due / Unpaid', value: 'unpaid' },
  ];

  // Receipt Dialog
  reportDialog = false;
  simpleReceiptDialog = false;
  currentReceipt: MoneyReceiptResponse | null = null;

  private fb = inject(FormBuilder);
  private billMasterService = inject(BillMasterService);
  private messageService = inject(MessageService);

  ngOnInit() {
    this.initFilterForm();
    this.initYearOptions();
    this.initializeColumns();
    this.initializeTableConfig();
    this.loadSummary();
  }

  private initFilterForm() {
    this.filterForm = this.fb.group({
      search: [''],
      month: [null],
      year: [null],
      paymentStatus: [null],
      fromDate: [null],
      toDate: [null],
    });
  }

  /** Formats a Date as yyyy-MM-dd using local date parts (avoids UTC day shift). */
  private toDateParam(date: Date | null): string | null {
    if (!date) return null;
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }

  private initYearOptions() {
    const currentYear = new Date().getFullYear();
    this.years = [{ label: 'All Years', value: null }];
    for (let y = currentYear + 1; y >= currentYear - 5; y--) {
      this.years.push({ label: y.toString(), value: y });
    }
  }

  initializeColumns(): void {
    this.columns = [
      {
        field: 'voucherNo',
        header: 'Voucher No',
        sortable: true,
      },
      {
        field: 'studentName',
        header: 'Student Name',
        sortable: true,
      },
      {
        field: 'stdCID',
        header: 'StdCID',
        sortable: true,
      },
      {
        field: 'monthName',
        header: 'Months / Period',
        sortable: false,
      },
      {
        field: 'billCount',
        header: 'Bills',
        sortable: true,
        dataType: 'number',
      },
      {
        field: 'totalAmount',
        header: 'Total Amount',
        sortable: true,
        dataType: 'number',
      },
      {
        field: 'totalPaidAmount',
        header: 'Total Paid Amount',
        sortable: true,
        dataType: 'number',
      },
      {
        field: 'totalDueAmount',
        header: 'Total Due Amount',
        sortable: true,
        dataType: 'number',
      },
      {
        field: 'totalPaidBkashAmount',
        header: 'Total Paid bKash',
        sortable: true,
        dataType: 'number',
      },
      {
        field: 'totalPaidCashAmount',
        header: 'Total Paid Cash',
        sortable: true,
        dataType: 'number',
      },
      {
        field: 'formattedTransactionDate',
        header: 'Transaction Date',
        sortable: true,
      },
      {
        field: 'paymentStatus',
        header: 'Status',
        sortable: false,
      },
      {
        isActionColumn: true,
        field: 'Actions',
        header: 'Receipt',
        actions: [
          {
            label: 'Receipt',
            icon: 'pi pi-file',
            callback: (row: StudentBillHistoryResponse) => this.viewReceipt(row),
            visible: (row: StudentBillHistoryResponse) => row.totalPaidAmount > 0,
          },
          {
            label: 'Money Receipt',
            icon: 'pi pi-receipt',
            callback: (row: StudentBillHistoryResponse) => this.viewReceipt(row, true),
            visible: (row: StudentBillHistoryResponse) => row.totalPaidAmount > 0,
          },
        ],
      },
    ];
  }

  initializeTableConfig(): void {
    this.tableConfig = {
      pageSize: 10,
      pageSizeOptions: [10, 25, 50, 100],
      showSearch: true,
      searchPlaceholder: 'Search by Voucher No, Student Name, StdCID, Month, Year...',
      emptyMessage: 'No student bill history records found.',
      showCreateButton: false,
      showCheckboxColumn: false,
    };
  }

  loadSummary() {
    this.isLoadingSummary = true;
    const formVal = this.filterForm.value;
    const filters: any[] = [];

    if (formVal.month) {
      filters.push({ field: 'billmonth', value: formVal.month });
    }
    if (formVal.year) {
      filters.push({ field: 'billyear', value: formVal.year });
    }
    const fromDate = this.toDateParam(formVal.fromDate);
    const toDate = this.toDateParam(formVal.toDate);
    if (fromDate) {
      filters.push({ field: 'fromdate', value: fromDate });
    }
    if (toDate) {
      filters.push({ field: 'todate', value: toDate });
    }

    const payload = {
      search: formVal.search || '',
      filters: filters,
    };

    this.billMasterService.getStudentBillHistorySummary(payload).subscribe({
      next: (res) => {
        this.isLoadingSummary = false;
        if (res.isSuccess && res.data) {
          this.summary = res.data;
        }
      },
      error: () => {
        this.isLoadingSummary = false;
      },
    });
  }

  applyFilters() {
    if (!this.tableComponent) return;

    const formVal = this.filterForm.value;
    if (formVal.search !== undefined) {
      this.tableComponent.currentState.searchQuery = formVal.search;
    }

    this.tableComponent.currentState.customFilters = {};

    if (formVal.month) {
      this.tableComponent.currentState.customFilters['billmonth'] = formVal.month;
    }
    if (formVal.year) {
      this.tableComponent.currentState.customFilters['billyear'] = formVal.year;
    }
    if (formVal.paymentStatus) {
      this.tableComponent.currentState.customFilters['paymentstatus'] =
        formVal.paymentStatus;
    }
    const fromDate = this.toDateParam(formVal.fromDate);
    const toDate = this.toDateParam(formVal.toDate);
    if (fromDate) {
      this.tableComponent.currentState.customFilters['fromdate'] = fromDate;
    }
    if (toDate) {
      this.tableComponent.currentState.customFilters['todate'] = toDate;
    }

    this.tableComponent.currentState.page = 0;
    this.tableComponent.loadData();
    this.loadSummary();
  }

  resetFilters() {
    this.filterForm.reset({
      search: '',
      month: null,
      year: null,
      paymentStatus: null,
      fromDate: null,
      toDate: null,
    });

    if (this.tableComponent) {
      this.tableComponent.resetFilters();
    }
    this.loadSummary();
  }

  /** simple = true opens the new Money Receipt format; otherwise the detailed receipt. */
  viewReceipt(bill: StudentBillHistoryResponse, simple = false) {
    const receiptObs = bill.voucherNo
      ? this.billMasterService.getVoucherMoneyReceipt(bill.voucherNo, bill.stdCID)
      : this.billMasterService.getMoneyReceipt(bill.id);

    receiptObs.subscribe({
      next: (res) => {
        if (res.isSuccess && res.data) {
          this.currentReceipt = res.data;
          if (simple) this.simpleReceiptDialog = true;
          else this.reportDialog = true;
        } else {
          this.messageService.add({
            severity: 'warn',
            summary: 'Notice',
            detail: res.notificationMessage || 'No receipt details available for this voucher.',
          });
        }
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load voucher receipt details.',
        });
      },
    });
  }

  hideReportDialog() {
    this.reportDialog = false;
    this.currentReceipt = null;
  }

  printReceipt() {
    const printContent = document.getElementById('history-print-section');
    if (!printContent) return;

    const iframe = document.createElement('iframe');
    iframe.style.position = 'fixed';
    iframe.style.right = '0';
    iframe.style.bottom = '0';
    iframe.style.width = '0';
    iframe.style.height = '0';
    iframe.style.border = '0';
    document.body.appendChild(iframe);

    const doc = iframe.contentWindow?.document;
    if (!doc) return;

    // Collect all stylesheets from head
    let stylesHtml = '';
    const styleSheets = document.querySelectorAll('link[rel="stylesheet"], style');
    styleSheets.forEach((s) => {
      stylesHtml += s.outerHTML;
    });

    doc.open();
    doc.write(`
      <!DOCTYPE html>
      <html>
        <head>
          <base href="${document.baseURI}">
          <title>Money Receipt - ${this.currentReceipt?.studentName || 'Student'}</title>
          ${stylesHtml}
          <style>
            @page {
              size: A4 portrait;
              margin: 8mm 10mm;
            }
            body {
              background: #ffffff !important;
              color: #0f172a !important;
              margin: 0 !important;
              padding: 0 !important;
              font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif !important;
            }
            #history-print-section {
              width: 100% !important;
              padding: 0 !important;
              margin: 0 !important;
              background: #ffffff !important;
            }
            .receipt-part {
              page-break-inside: avoid;
            }
            .receipt-divider {
              page-break-after: avoid;
            }
          </style>
        </head>
        <body>
          <div id="history-print-section">
            ${printContent.innerHTML}
          </div>
        </body>
      </html>
    `);
    doc.close();

    // Wait for images (pad header) to finish loading so they appear in the print/PDF
    const images = Array.from(doc.images);
    const imagesLoaded = Promise.all(
      images.map((img) =>
        img.complete
          ? Promise.resolve()
          : new Promise<void>((resolve) => {
              img.onload = () => resolve();
              img.onerror = () => resolve();
            })
      )
    );

    imagesLoaded.then(() => {
      setTimeout(() => {
        iframe.contentWindow?.focus();
        iframe.contentWindow?.print();
        setTimeout(() => {
          document.body.removeChild(iframe);
        }, 1000);
      }, 300);
    });
  }
}
