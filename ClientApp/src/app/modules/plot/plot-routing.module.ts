import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';
import { permissionGuard } from '../../core/guards/permission.guard';
import { AppLayout } from '../../shared/layout/dashboard-layout/component/app.layout';
import { PaymentSchemeComponent } from './payment-scheme/payment-scheme.component';
import { PlotSetupComponent } from './plot-setup/plot-setup.component';
import { PlotBookingComponent } from './plot-booking/plot-booking.component';
import { PlotCollectionComponent } from './plot-collection/plot-collection.component';
import { CreditRealizationComponent } from './credit-realization/credit-realization.component';
import { PlotLedgerComponent } from './plot-ledger/plot-ledger.component';

const routes: Routes = [
  {
    path: '',
    //canActivate: [authGuard],
    component: AppLayout,
    children: [
      {
        path: 'payment-scheme',
        component: PaymentSchemeComponent,
        //canActivate: [authGuard, permissionGuard('/plot/payment-scheme')],
      },
      {
        path: 'setup',
        component: PlotSetupComponent,
        //canActivate: [authGuard, permissionGuard('/plot/setup')],
      },
      {
        path: 'booking',
        component: PlotBookingComponent,
        //canActivate: [authGuard, permissionGuard('/plot/booking')],
      },
      {
        path: 'collection',
        component: PlotCollectionComponent,
        //canActivate: [authGuard, permissionGuard('/plot/collection')],
      },
      {
        path: 'credit-realization',
        component: CreditRealizationComponent,
        //canActivate: [authGuard, permissionGuard('/plot/credit-realization')],
      },
      {
        path: 'ledger',
        component: PlotLedgerComponent,
        //canActivate: [authGuard, permissionGuard('/plot/ledger')],
      },
      { path: '', redirectTo: 'credit-realization', pathMatch: 'full' },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class PlotRoutingModule {}
