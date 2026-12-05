/*
  The two booking rules written in the workbook, as starting payment schemes for one tenant.
  Optional (they can also be typed in on the Payment Scheme Setting screen).
  Set @TenantId first: SELECT Id, * FROM the tenant table. Safe to run more than once.

  The workbook ends the first rule on 30-12-2022 and starts the second on 01-01-2023.
  The first one here runs to 31-12-2022 so a sale on that day is not left without a scheme.
  Installments (36), surcharge (25%) and extra years (2) follow the workbook example.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @TenantId uniqueidentifier = NULL;

IF @TenantId IS NULL
BEGIN
    RAISERROR('Set @TenantId at the top of this script before running it.', 16, 1);
    RETURN;
END;

-- Skipped if the tenant already has any scheme, so nothing typed on screen is duplicated.
IF NOT EXISTS (SELECT 1 FROM tb_plot_PaymentSchemes WHERE TenantId = @TenantId AND IsDeleted = 0)
    INSERT INTO tb_plot_PaymentSchemes
        (Id, SchemeName, EffectiveFrom, EffectiveTo, BookingMoneyPerKatha, DownPaymentPercent,
         InstallmentMonths, SurchargePercent, ExtraYears, IsActive, IsDeleted, CreatedById, CreatedDate, TenantId)
    VALUES
        (NEWID(), N'Booking up to 2022', '2000-01-01', '2022-12-31', 10000, 10, 36, 25, 2, 1, 0,
         '00000000-0000-0000-0000-000000000000', GETDATE(), @TenantId),
        (NEWID(), N'Booking from 2023', '2023-01-01', NULL, 20000, 20, 36, 25, 2, 1, 0,
         '00000000-0000-0000-0000-000000000000', GETDATE(), @TenantId);
