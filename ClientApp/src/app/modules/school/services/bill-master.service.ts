import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../core/models/api-response';

export interface ProcessBillRequest {
  admissionId: string;
  billMonth: number;
  billYear: number;
}

export interface BillDetailResponse {
  id: string;
  billMasterId: string;
  feeTemplateDetailId: string;
  feeHeadId: string;
  feeHeadName?: string;
  amount: number;
}

export interface BillMasterResponse {
  id: string;
  admissionId: string;
  admissionRollNo?: string;
  stdCID?: string;
  studentName?: string;
  billMonth: number;
  monthName?: string;
  billYear: number;
  totalAmount: number;
  isActive: boolean;
  partialAmount: number;
  details: BillDetailResponse[];
}

export interface BillDetailRequest {
  id: string;
  feeTemplateDetailId: string;
  feeHeadId: string;
  amount: number;
}

export interface BillMasterRequest {
  id: string;
  admissionId: string;
  billMonth: number;
  billYear: number;
  totalAmount: number;
  stdCID: string;
  isActive: boolean;
  transactionType: number;
  bankName?: string;
  accountNo?: string;
  transactionNo?: string;
  voucherNo?: string;
  particulars?: string;
  details: BillDetailRequest[];
}

export interface BillMasterList {
  items: BillMasterResponse[];
  totalRecord: number;
  page: number;
  pageSize: number;
}

export interface PaidBillResponse {
  id: string;
  admissionId: string;
  studentName?: string;
  stdCID?: string;
  transactionType?: string;
  billMonth: number;
  monthName?: string;
  billYear: number;
  totalAmount: number;
  isActive: boolean;
  createdDate: string;
}

export interface StudentBillHistoryResponse {
  id: string;
  admissionId: string;
  studentId?: string;
  studentName: string;
  stdCID: string;
  billMonth: number;
  monthName: string;
  billYear: number;
  voucherNo?: string;
  billCount?: number;
  totalAmount: number;
  totalPaidAmount: number;
  totalDueAmount: number;
  totalPaidBkashAmount: number;
  totalPaidCashAmount: number;
  totalPaidBankAmount: number;
  transactionDate?: string;
  formattedTransactionDate?: string;
  paymentStatus: string;
  createdDate: string;
}

export interface StudentBillHistorySummaryResponse {
  totalBillsCount: number;
  overallTotalAmount: number;
  overallTotalPaidAmount: number;
  overallTotalDueAmount: number;
  overallTotalPaidCashAmount: number;
  overallTotalPaidBkashAmount: number;
}

export interface MultiMonthBillCollectionRequest {
  studentId: string;
  billMasterIds: string[];
  collectionAmount: number;
  transactionType: number;
  bankName?: string;
  accountNo?: string;
  transactionNo?: string;
  voucherNo?: string;
  particulars?: string;
  additionalDetails: any;
}

export interface MultiMonthBillCollectionResponse {
  voucherNo: string;
  paidBillsCount: number;
}

export interface MultiMonthReceiptDetail {
  month: string;
  total: number;
  collection: number;
  due: number;
}

export interface MultiMonthMoneyReceiptResponse {
  receiptNo: string;
  date: string;
  studentName: string;
  admissionNo: string;
  className: string;
  details: MultiMonthReceiptDetail[];
  totalAmount: number;
  collectionAmount: number;
  dueAmount: number;
  paymentMethod: string;
  transactionType: string;
}

export interface MoneyReceiptDetail {
  sn: number;
  accountHead: string;
  month: string;
  transID: string;
  amount: number;
}

export interface MoneyReceiptPaymentRow {
  sn: number;
  source: string;
  paymentMethod: string;
  accountOrBank: string;
  trxNoOrVoucher: string;
  transactionDate: string;
  particulars: string;
  amount: number;
}

export interface MoneyReceiptResponse {
  billMasterId: string;
  studentName: string;
  studentID: string;
  phone: string;
  className: string;
  date: string;
  manualMR: number;
  invID: string;
  totalAmount: number;
  totalBilledAmount: number;
  cashAmount: number;
  bankAmount: number;
  bkashAmount: number;
  totalPaidAmount: number;
  totalDueAmount: number;
  billMonth: number;
  billYear: number;
  monthName: string;
  voucherNo: string;
  paymentStatus: string;
  inword: string;
  details: MoneyReceiptDetail[];
  paymentRows: MoneyReceiptPaymentRow[];
}

@Injectable({
  providedIn: 'root',
})
export class BillMasterService {
  private http = inject(HttpClient);
  private apiUrl = '/BillMaster';

  processBill(request: ProcessBillRequest): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(
      `${this.apiUrl}/process-bill`,
      request,
    );
  }

  getBillMasters(): Observable<ApiResponse<BillMasterList>> {
    return this.http.post<ApiResponse<BillMasterList>>(
      `${this.apiUrl}/get-bill-master-list`,
      {},
    );
  }

  getPaidBillList(request?: any): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(
      `${this.apiUrl}/get-paid-bill-list`,
      request || {},
    );
  }

  getBillMasterById(id: string): Observable<ApiResponse<BillMasterResponse>> {
    return this.http.get<ApiResponse<BillMasterResponse>>(
      `${this.apiUrl}/${id}`,
    );
  }

  updateBillMaster(
    billMaster: BillMasterRequest,
  ): Observable<ApiResponse<BillMasterResponse>> {
    return this.http.put<ApiResponse<BillMasterResponse>>(
      `${this.apiUrl}/update-bill-master`,
      billMaster,
    );
  }

  getMoneyReceipt(id: string): Observable<ApiResponse<MoneyReceiptResponse>> {
    return this.http.get<ApiResponse<MoneyReceiptResponse>>(
      `${this.apiUrl}/get-money-receipt/${id}`,
    );
  }

  getVoucherMoneyReceipt(
    voucherNo: string,
    stdCID?: string,
  ): Observable<ApiResponse<MoneyReceiptResponse>> {
    const params: Record<string, string> = { voucherNo };
    if (stdCID && stdCID !== 'N/A') {
      params['stdCID'] = stdCID;
    }
    return this.http.get<ApiResponse<MoneyReceiptResponse>>(
      `${this.apiUrl}/get-voucher-money-receipt`,
      { params },
    );
  }

  processMultiMonthBill(
    request: MultiMonthBillCollectionRequest,
  ): Observable<ApiResponse<MultiMonthBillCollectionResponse>> {
    return this.http.post<ApiResponse<MultiMonthBillCollectionResponse>>(
      `${this.apiUrl}/process-multi-month-bill`,
      request,
    );
  }

  getMultiMonthMoneyReceipt(
    voucherNo: string,
  ): Observable<ApiResponse<MultiMonthMoneyReceiptResponse>> {
    return this.http.get<ApiResponse<MultiMonthMoneyReceiptResponse>>(
      `${this.apiUrl}/get-multi-month-money-receipt/${voucherNo}`,
    );
  }

  getStudentPaidBillReport(
    studentId: string,
  ): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(
      `${this.apiUrl}/get-student-paid-bill-report/${studentId}`,
    );
  }

  getStudentBillHistoryList(request?: any): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(
      `${this.apiUrl}/get-student-bill-history-list`,
      request || {},
    );
  }

  getStudentBillHistorySummary(
    request?: any,
  ): Observable<ApiResponse<StudentBillHistorySummaryResponse>> {
    return this.http.post<ApiResponse<StudentBillHistorySummaryResponse>>(
      `${this.apiUrl}/get-student-bill-history-summary`,
      request || {},
    );
  }
}
