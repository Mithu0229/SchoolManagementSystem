import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse } from '../../core/models/api-response';
import {
  BookingOption,
  PaymentScheme,
  PlotOption,
  PlotStatement,
} from './plot.models';

export type PlotResource = 'PlotPaymentScheme' | 'Plot' | 'PlotBooking' | 'PlotCollection';

@Injectable({ providedIn: 'root' })
export class PlotService {
  private http = inject(HttpClient);

  save(resource: PlotResource, body: object, isUpdate: boolean): Observable<ApiResponse> {
    const request = isUpdate
      ? this.http.put<ApiResponse>(`/${resource}/update`, body)
      : this.http.post<ApiResponse>(`/${resource}/save`, body);
    return request.pipe(map(ensureSuccess));
  }

  delete(resource: PlotResource, id: string): Observable<ApiResponse> {
    return this.http.delete<ApiResponse>(`/${resource}/delete/${id}`).pipe(map(ensureSuccess));
  }

  resolveScheme(saleDate: string): Observable<PaymentScheme | null> {
    return this.http
      .get<ApiResponse<PaymentScheme>>('/PlotPaymentScheme/resolve', {
        params: new HttpParams().set('saleDate', saleDate),
      })
      .pipe(map((res) => ensureSuccess(res).data ?? null));
  }

  /** Free plots, plus `includeId` (the plot already on the booking being edited). */
  plotOptions(includeId?: string): Observable<PlotOption[]> {
    let params = new HttpParams();
    if (includeId) params = params.set('includeId', includeId);
    return this.http
      .get<ApiResponse<PlotOption[]>>('/Plot/dropdown', { params })
      .pipe(map((res) => ensureSuccess(res).data ?? []));
  }

  bookingOptions(): Observable<BookingOption[]> {
    return this.http
      .get<ApiResponse<BookingOption[]>>('/PlotBooking/dropdown')
      .pipe(map((res) => ensureSuccess(res).data ?? []));
  }

  /** Save the three ERP APIs into the ERP_ tables (rows are updated, never duplicated). */
  syncFromErp(): Observable<ApiResponse> {
    return this.http.post<ApiResponse>('/ErpPlot/sync', {}).pipe(map(ensureSuccess));
  }

  /** ERP customers from ERP_LedgerSummaries; id is the ERP customer id. */
  erpCustomerOptions(): Observable<BookingOption[]> {
    return this.http
      .get<ApiResponse<BookingOption[]>>('/ErpPlot/dropdown')
      .pipe(map((res) => ensureSuccess(res).data ?? []));
  }

  /** Credit realization and ledger for one ERP customer, from the ERP_ tables. */
  erpStatement(customerId: string): Observable<PlotStatement | null> {
    return this.http
      .get<ApiResponse<PlotStatement>>(`/ErpPlot/${customerId}/statement`)
      .pipe(map((res) => ensureSuccess(res).data ?? null));
  }

  statement(bookingId: string): Observable<PlotStatement | null> {
    return this.http
      .get<ApiResponse<PlotStatement>>(`/PlotBooking/${bookingId}/statement`)
      .pipe(map((res) => ensureSuccess(res).data ?? null));
  }
}

/**
 * The API answers HTTP 200 even when it refuses a request, with isSuccess false in the body.
 * Turn that into an error, shaped like an HttpErrorResponse so apiError reads either one.
 */
function ensureSuccess<R extends ApiResponse>(res: R): R {
  if (!res.isSuccess) throw { error: res };
  return res;
}

/** The API puts business-rule messages in notificationMessage. */
export function apiError(err: any, fallback: string): string {
  return err?.error?.notificationMessage || err?.error?.errors?.[0] || fallback;
}
