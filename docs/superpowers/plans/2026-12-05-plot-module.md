# Plot Module Implementation Plan

**Goal:** Plot Management module (6 menus) with API and Angular screens, per `../specs/2026-12-05-plot-module-design.md`.

**Architecture:** Four tenant entities; one pure calculator; MediatR handlers grouped one file per entity; new lazy Angular route `plot`.

**Tech stack:** .NET 9, EF Core 9 (SQL Server), Angular + PrimeNG. Execution: native, in this session. No commits unless asked.

## Review Focus
1. Receipt after the last schedule year: must still be counted (schedule extends).
2. Overpayment: no surcharge on a negative balance.
3. Term not divisible by 12: last year bills only the remaining months.
4. Receipt dated exactly on a due date, or before the sale date.
5. Another tenant's booking/plot id sent to the API: rejected.

## Task 1: Calculator (test first)
- Create `SchoolManagementSystem.Application/School/Plots/PlotCreditCalculator.cs`
- `PlotCreditCalculator.Calculate(PlotCreditInput, DateTime asOf) -> PlotCreditResult`
- Harness in the scratchpad asserts workbook values (H20..H24 = 1597916.67, 3170312.50, 5204557.29, 6505696.61, 8132120.77) and Review Focus 1-4.

## Task 2: API
- Domain `Entities/Schools/Plot*.cs`; Infrastructure configurations, repositories, DbSets, UnitOfWork, DI.
- Application `School/Plots/` features; controllers `PlotPaymentScheme`, `Plot`, `PlotBooking`, `PlotCollection`.
- Routes: `get-list`, `{id}`, `save`, `update`, `delete/{id}`; plus `PlotPaymentScheme/resolve?saleDate=`, `Plot/dropdown?includeId=`, `PlotBooking/dropdown`, `PlotBooking/{id}/statement`.
- EF migration `AddPlotModule`; SQL script in `database/plot-module/` (tables, default schemes are per tenant so added from the screen, menu rows).
- Verify against a throwaway LocalDB (Review Focus 5, delete and duplicate rules).

## Task 3: Angular
- `ClientApp/src/app/modules/plot/`: `plot.models.ts`, `plot.service.ts`, `plot-routing.module.ts`, six components.
- Paths: `/plot/payment-scheme`, `/plot/setup`, `/plot/booking`, `/plot/collection`, `/plot/credit-realization`, `/plot/ledger`.
- Build to a scratch output path, not `dist`.

## Task 4: Verify and review
Solution build, harness, Angular build, screens checked in the browser, one reviewer pass.
