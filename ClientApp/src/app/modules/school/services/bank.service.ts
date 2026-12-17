import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../core/models/api-response';

export interface Bank {
  id?: string;
  bankName: string;
  branchName?: string;
  accountNo?: string;
  accountName?: string;
  routingNo?: string;
  isActive: boolean;
}

export interface BankList {
  items: Bank[];
  totalRecord: number;
  page: number;
  pageSize: number;
}

@Injectable({
  providedIn: 'root',
})
export class BankService {
  private http = inject(HttpClient);
  private apiUrl = '/Bank';

  getBanks(): Observable<ApiResponse<BankList>> {
    return this.http.post<ApiResponse<BankList>>(`${this.apiUrl}/get-bank-list`, {});
  }

  getBank(id: string): Observable<ApiResponse<Bank>> {
    return this.http.get<ApiResponse<Bank>>(`${this.apiUrl}/${id}`);
  }

  createBank(bank: Bank): Observable<ApiResponse<Bank>> {
    return this.http.post<ApiResponse<Bank>>(`${this.apiUrl}/save-bank`, bank);
  }

  updateBank(bank: Bank): Observable<ApiResponse<Bank>> {
    return this.http.put<ApiResponse<Bank>>(`${this.apiUrl}/update-bank`, bank);
  }

  deleteBank(id: string): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.apiUrl}/delete-bank/${id}`);
  }

  getBankDropdown(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/get-bank-dropdown`);
  }
}
