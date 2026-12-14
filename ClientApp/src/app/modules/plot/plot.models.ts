export interface PaymentScheme {
  id: string;
  schemeName: string;
  effectiveFrom: string;
  effectiveTo: string | null;
  bookingMoneyPerKatha: number;
  downPaymentPercent: number;
  installmentMonths: number;
  surchargePercent: number;
  extraYears: number;
  isActive: boolean;
}

export interface PlotItem {
  id: string;
  projectName: string;
  blockName: string | null;
  plotNo: string;
  katha: number;
  ratePerKatha: number;
  isActive: boolean;
}

export interface PlotOption {
  id: string;
  name: string;
  katha: number;
  ratePerKatha: number;
}

export interface BookingOption {
  id: string;
  name: string;
}

export interface PlotBooking {
  id: string;
  ercId: string;
  customerName: string;
  mobile: string | null;
  address: string | null;
  plotId: string;
  plotName: string;
  saleDate: string;
  katha: number;
  ratePerKatha: number;
  bookingMoneyPerKatha: number;
  downPaymentPercent: number;
  installmentMonths: number;
  surchargePercent: number;
  extraYears: number;
  totalValue: number;
  isActive: boolean;
}

export interface PlotReceipt {
  id: string;
  plotBookingId: string;
  receiptNo: string;
  receiptDate: string;
  amount: number;
  paymentMode: string | null;
  remarks: string | null;
  isActive: boolean;
}

export interface CreditRow {
  yearNo: number;
  dueDate: string;
  yearlyReceivable: number;
  totalReceivable: number;
  yearReceived: number;
  cumDue: number;
  cumCredit: number;
  totalCumCredit: number;
  isProjected: boolean;
}

export interface CreditResult {
  bookingMoneyValue: number;
  downPaymentValue: number;
  totalValue: number;
  perInstallment: number;
  yearlyInstallment: number;
  closeDate: string;
  totalReceived: number;
  rows: CreditRow[];
}

export interface LedgerLine {
  receiptNo: string;
  receiptDate: string;
  paymentMode: string | null;
  remarks: string | null;
  amount: number;
  totalReceived: number;
  balance: number;
}

export interface PlotStatement {
  booking: PlotBooking;
  credit: CreditResult;
  ledger: LedgerLine[];
}
