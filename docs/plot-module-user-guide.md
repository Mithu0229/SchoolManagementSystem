# Plot Management: step-by-step guide

## Workflow

```
0. Menu setup (once)
        |
1. Payment Scheme Setting ---- booking money, down payment %, installments by sale date
        |
2. Plot Setup ---------------- project, block, plot, katha, rate
        |
3. Plot Booking -------------- ERC ID + customer + plot + sale date (terms come from the scheme)
        |
4. Plot Collection ----------- money receipts (repeat for every payment)
        |
5. Credit Realization -------- yearly due and 25% credit
        |
6. Plot Ledger --------------- receipts, running total, balance
```

Each step needs the one above it. To undo, go from the bottom up: delete receipts, then the booking, then the plot.

## 0. Menu setup (once)

While the permission checks in `plot-routing.module.ts` are commented out, you can skip this step and open the URLs directly: `/plot/payment-scheme`, `/plot/setup`, `/plot/booking`, `/plot/collection`, `/plot/credit-realization`, `/plot/ledger`. You still have to sign in, with a user that belongs to a school.

To add the sidebar menu:

1. Open `database/plot-module/02_plot_menu.sql` in SQL Server Management Studio, on the same database the API uses.
2. Set the role your login holds. In the local database `PersonalImpDBV3` that is the `Branch` role:
   ```sql
   DECLARE @RoleId uniqueidentifier = '990FDD19-959F-4986-A889-70FAAC5D7CD4';
   ```
3. Run it, then log out of the app and log in again. "Plot Management" appears in the sidebar.

Log in as a user of the tenant that owns the data (AK School). A user with no tenant sees empty lists, and anything they save reports success but never appears.

## 1. Payment Scheme Setting

Active schemes cannot have overlapping dates. To add "Booking 2022", first edit the older scheme so that it ends on 31/12/2021 (and rename it "Booking up to 2021"). In `PersonalImpDBV3` this is already done.

| Scheme | Sale date | Booking / katha | Down payment | Installments | Surcharge |
|---|---|---|---|---|---|
| Booking up to 2021 | 01/01/2000 to 31/12/2021 | 10,000 | 10% | 36 | 25% |
| Booking 2022 | 01/01/2022 to 31/12/2022 | 10,000 | 10% | 36 | 25% |
| Booking from 2023 | from 01/01/2023 | 20,000 | 20% | 36 | 25% |

## 2. Plot Setup: Add Plot

| Field | Enter |
|---|---|
| Project Name | Lake View |
| Block | B |
| Plot No | 07 |
| Katha | 3 |
| Rate per Katha | 600000 |

Save. The list shows the plot as **Available**.

## 3. Plot Booking: Add Booking

| Field | Enter |
|---|---|
| ERC ID | 1441 |
| Customer Name | Sample Customer Two |
| Mobile | 01700000000 |
| Address | Dhaka |
| Plot | Lake View / Block B / Plot 07 |
| Sale Date | 15 June 2022 |

Choosing the plot fills in katha and rate. Choosing the sale date fills in the 2022 terms (10,000 per katha, 10%, 36, 25%, 2).

Check the preview before saving: total **1,800,000**, booking money **30,000**, down payment **180,000**, per installment **44,166.67**.

## 4. Plot Collection: Add Receipt (four times)

Booking: `1441 - Sample Customer Two`.

| Receipt No | Date | Amount | Mode |
|---|---|---|---|
| MR-2001 | 15 June 2022 | 210000 | Cash |
| MR-2002 | 10 January 2023 | 300000 | Bank |
| MR-2003 | 01 December 2023 | 500000 | Cheque |
| MR-2004 | 05 January 2025 | 400000 | Mobile Banking |

## 5. Credit Realization: select 1441

Total received **1,410,000**, yearly installment **530,000**, close date **15-Jun-2025**.

| Year | Due date | Yearly receivable | Total receivable | Received | Cum. due | Cum. credit |
|---|---|---|---|---|---|---|
| 1 | 15-Jun-2023 | 740,000.00 | 740,000.00 | 510,000.00 | 230,000.00 | 287,500.00 |
| 2 | 15-Jun-2024 | 530,000.00 | 817,500.00 | 500,000.00 | 317,500.00 | 396,875.00 |
| 3 | 15-Jun-2025 | 530,000.00 | 926,875.00 | 400,000.00 | 526,875.00 | 658,593.75 |
| 4 | 15-Jun-2026 | 0.00 | 658,593.75 | 0.00 | 658,593.75 | 823,242.19 |
| 5 (projected) | 15-Jun-2027 | 0.00 | 823,242.19 | 0.00 | 823,242.19 | 1,029,052.73 |

How a row is worked out:

- Total receivable = this year's receivable + last year's cumulative credit.
- Cum. due = total receivable - received in that year.
- Cum. credit = cum. due + 25% (no surcharge when nothing is due).

## 6. Plot Ledger: select 1441

| Date | Receipt | Amount | Total received | Balance |
|---|---|---|---|---|
| 15-Jun-2022 | MR-2001 | 210,000 | 210,000 | 1,590,000 |
| 10-Jan-2023 | MR-2002 | 300,000 | 510,000 | 1,290,000 |
| 01-Dec-2023 | MR-2003 | 500,000 | 1,010,000 | 790,000 |
| 05-Jan-2025 | MR-2004 | 400,000 | 1,410,000 | 390,000 |

The ledger balance is price minus money received. It does not include the surcharge; that is on Credit Realization.

Use **Print** on either report.

## Checks worth trying

| Do this | Expected |
|---|---|
| Add a receipt with number MR-2001 again | Refused: receipt number already used |
| Book plot Lake View B/07 again | Not offered in the plot list |
| Delete plot Lake View B/07 | Refused: the plot is booked |
| Delete booking 1441 | Refused: it has money receipts |
| Add a scheme from 01/01/2024 | Refused: dates overlap an active scheme |
| Edit a receipt amount, reopen Credit Realization | Figures recalculate |
