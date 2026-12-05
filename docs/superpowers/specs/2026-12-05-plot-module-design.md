# Plot module: design (approved 2026-12-05)

Source: `Credit Realization Calculation  Plot Ledger Final.xlsx`, sheet `Analysis`.

## Intent
Sell plots on installment terms and see, per customer (ERC ID), the yearly credit realization the workbook computes.

## Menus ("Plot Management")
Payment Scheme Setting, Plot Setup, Plot Booking, Plot Collection, Credit Realization, Plot Ledger.

## Approaches
1. **Store inputs and receipts, compute the schedule on read** (chosen): editing a receipt can never leave stale figures.
2. Store yearly results: faster reads, goes stale.
3. Calculator only: no ledger.

## Data
- Payment scheme: date range, booking money per katha, down payment %, installments (months), surcharge %, extra years after close.
- Plot: project, block, plot no, katha, rate per katha. Booked/available is derived from bookings.
- Booking: ERC ID, customer, plot, sale date, and its **own copy** of katha, rate and scheme terms (prefilled, editable).
- Collection: money receipt (number, date, amount, mode) against a booking. This replaces `CustomerLedgerMap`.

All tenant-scoped, soft-deleted, same MediatR/repository pattern as Fee Head.

## Calculation
- Total = rate × katha. Booking value = katha × booking money. Down payment = total × %.
- Per installment = (total − booking − down payment) / months. Close date = sale date + months.
- Year n due date = sale date + 12n months. Receivable = installments falling in year n; year 1 also adds booking and down payment.
- Total receivable = receivable + previous year's cumulative credit.
- Received = receipts after the previous due date up to this one (year 1 includes anything earlier).
- Cum. due = total receivable − received. Cum. credit = due × (1 + surcharge) when due > 0, otherwise the due unchanged.
- Rows: term years + extra years, extended if a receipt falls later. Nothing is receivable after the term.
- Rows with a due date after today are marked "projected" (builder's call).

## Rules
- ERC ID unique; one live booking per plot; receipt number unique.
- A booked plot, or a booking with receipts, cannot be deleted.

## Constraints
Never run migrations or the API against the configured remote databases. Deliver a migration and SQL script for the user to apply. Leave the user's local edits (environment.ts, launchSettings.json, ClientApp/dist) alone.
