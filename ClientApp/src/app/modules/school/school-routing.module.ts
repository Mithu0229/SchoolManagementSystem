import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { InstituteComponent } from './components/institute/institute.component';

import { BranchComponent } from './components/branch/branch.component';
import { FinancialYearComponent } from './components/financial-year/financial-year.component';
import { AcademicSessionComponent } from './components/academic-session/academic-session.component';
import { AcademicClassComponent } from './components/academic-class/academic-class.component';
import { SectionComponent } from './components/section/section.component';
import { ShiftComponent } from './components/shift/shift.component';
import { StudentGroupComponent } from './components/student-group/student-group.component';
import { FeeHeadComponent } from './components/fee-head/fee-head.component';
import { StudentFeeLedgerComponent } from './components/student-fee-ledger/student-fee-ledger.component';
import { StudentComponent } from './components/student/student.component';
import { StudentListComponent } from './components/student-list/student-list.component';
import { AdmissionComponent } from './components/admission/admission.component';
import { FeeTemplateComponent } from './components/fee-template/fee-template.component';
import { FeeCollectionComponent } from './components/fee-collection/fee-collection.component';
import { BillProcessComponent } from './components/bill-process/bill-process.component';
import { BillCollectionComponent } from './components/bill-collection/bill-collection.component';
import { PaidBillListComponent } from './components/paid-bill-list/paid-bill-list.component';
import { MultiMonthBillCollectionComponent } from './components/multi-month-bill-collection/multi-month-bill-collection.component';
import { StudentPaidBillsComponent } from './components/student-paid-bills/student-paid-bills.component';
import { StudentBillHistoryComponent } from './components/student-bill-history/student-bill-history.component';
import { TrialBalanceComponent } from './components/trial-balance/trial-balance.component';
import { CashbookComponent } from './components/cashbook/cashbook.component';
import { BankbookComponent } from './components/bankbook/bankbook.component';
import { IncomeStatementComponent } from './components/income-statement/income-statement.component';
import { BalanceSheetComponent } from './components/balance-sheet/balance-sheet.component';
import { GradingScaleComponent } from './components/grading-scale/grading-scale.component';
import { SubjectComponent } from './components/subject/subject.component';
import { TeacherComponent } from './components/teacher/teacher.component';
import { BankComponent } from './components/bank/bank.component';
import { StudentMarkEntryComponent } from './components/student-mark-entry/student-mark-entry.component';

import { AppLayout } from '../../shared/layout/dashboard-layout/component/app.layout';
import { authGuard } from '../../core/guards/auth.guard';
import { permissionGuard } from '../../core/guards/permission.guard';

const routes: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    component: AppLayout,
    children: [
      {
        path: 'institute',
        component: InstituteComponent,
        canActivate: [authGuard, permissionGuard('/institute')],
      },
      {
        path: 'branch',
        component: BranchComponent,
        canActivate: [authGuard, permissionGuard('/branch')],
      },
      {
        path: 'financial-year',
        component: FinancialYearComponent,
        canActivate: [authGuard, permissionGuard('/financial-year')],
      },
      {
        path: 'academic-session',
        component: AcademicSessionComponent,
        canActivate: [authGuard, permissionGuard('/academic-session')],
      },
      {
        path: 'academic-class',
        component: AcademicClassComponent,
        canActivate: [authGuard, permissionGuard('/academic-class')],
      },
      {
        path: 'section',
        component: SectionComponent,
        canActivate: [authGuard, permissionGuard('/section')],
      },
      {
        path: 'shift',
        component: ShiftComponent,
        canActivate: [authGuard, permissionGuard('/shift')],
      },
      {
        path: 'student-group',
        component: StudentGroupComponent,
        canActivate: [authGuard, permissionGuard('/student-group')],
      },
      {
        path: 'fee-head',
        component: FeeHeadComponent,
        canActivate: [authGuard, permissionGuard('/fee-head')],
      },
      {
        path: 'student-fee-ledger',
        component: StudentFeeLedgerComponent,
        canActivate: [authGuard, permissionGuard('/student-fee-ledger')],
      },
      {
        path: 'student',
        component: StudentComponent,
        canActivate: [authGuard, permissionGuard('/student')],
      },
      {
        path: 'student-list',
        component: StudentListComponent,
        canActivate: [authGuard, permissionGuard('/student-list')],
      },
      {
        path: 'admission',
        component: AdmissionComponent,
        canActivate: [authGuard, permissionGuard('/admission')],
      },
      {
        path: 'fee-template',
        component: FeeTemplateComponent,
        canActivate: [authGuard, permissionGuard('/fee-template')],
      },
      {
        path: 'fee-collection',
        component: FeeCollectionComponent,
        canActivate: [authGuard, permissionGuard('/fee-collection')],
      },
      {
        path: 'bill-process',
        component: BillProcessComponent,
        canActivate: [authGuard, permissionGuard('/bill-process')],
      },
      {
        path: 'bill-collection',
        component: BillCollectionComponent,
        canActivate: [authGuard, permissionGuard('/bill-collection')],
      },
      {
        path: 'paid-bill-list',
        component: PaidBillListComponent,
        canActivate: [authGuard, permissionGuard('/paid-bill-list')],
      },
      {
        path: 'multi-month-bill-collection',
        component: MultiMonthBillCollectionComponent,
        canActivate: [
          authGuard,
          permissionGuard('/multi-month-bill-collection'),
        ],
      },
      {
        path: 'student-paid-bills',
        component: StudentPaidBillsComponent,
        //canActivate: [authGuard, permissionGuard('/student-paid-bills')],
      },
      {
        path: 'student-bill-history',
        component: StudentBillHistoryComponent,
        canActivate: [authGuard],
      },
      {
        path: 'trial-balance',
        component: TrialBalanceComponent,
        canActivate: [authGuard],
      },
      {
        path: 'cashbook',
        component: CashbookComponent,
        canActivate: [authGuard],
      },
      {
        path: 'bankbook',
        component: BankbookComponent,
        canActivate: [authGuard],
      },
      {
        path: 'income-statement',
        component: IncomeStatementComponent,
        canActivate: [authGuard],
      },
      {
        path: 'balance-sheet',
        component: BalanceSheetComponent,
        canActivate: [authGuard],
      },
      {
        path: 'grading-scale',
        component: GradingScaleComponent,
        canActivate: [authGuard],
      },
      {
        path: 'subject',
        component: SubjectComponent,
        canActivate: [authGuard],
      },
      {
        path: 'teacher',
        component: TeacherComponent,
        canActivate: [authGuard],
      },
      {
        path: 'bank',
        component: BankComponent,
        //canActivate: [authGuard],
      },
      {
        path: 'exam-marks',
        component: StudentMarkEntryComponent,
        canActivate: [authGuard],
      },
      {
        path: 'knowledge-base',
        loadComponent: () =>
          import('../knowledge-base/knowledge-base.component').then(
            (m) => m.KnowledgeBaseComponent,
          ),
        //canActivate: [authGuard],
      },
      { path: '', redirectTo: 'institute', pathMatch: 'full' },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class SchoolRoutingModule {}
