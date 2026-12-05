import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { SelectModule } from 'primeng/select';
import { ToastModule } from 'primeng/toast';
import { PlotStatementScreen } from '../statement.base';

@Component({
  selector: 'app-plot-plot-ledger',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonModule, SelectModule, ToastModule],
  providers: [MessageService],
  templateUrl: './plot-ledger.component.html',
  styleUrl: '../statement.scss',
})
export class PlotLedgerComponent extends PlotStatementScreen {}
