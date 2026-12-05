/*
  Sample data from "Credit Realization Calculation  Plot Ledger Final.xlsx", for checking the screens.

  Adds, for one tenant:
    Payment Scheme Setting : the two booking rules written in the workbook
    Plot Setup             : Sample Project, plot S-01 (booked below) and plot S-02 (free, to try a booking)
    Plot Booking           : ERC 1440, MD. Forhad Hosen, 5 katha at 800,000, sold 06-05-2023
    Plot Collection        : 655,000 / 95,000 / 40,000  (total 790,000)

  The workbook gives the amount received in each year but no receipt dates, so the dates here are
  made up to fall in years 1, 2 and 3.

  Safe to run more than once. Remove it again with 05_plot_sample_data_remove.sql.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Leave NULL if you have only one tenant. Otherwise paste the tenant Id the script lists.
DECLARE @TenantId uniqueidentifier = NULL;

IF @TenantId IS NULL AND (SELECT COUNT(*) FROM tb_gs_Tenants WHERE IsDeleted = 0) = 1
    SELECT @TenantId = Id FROM tb_gs_Tenants WHERE IsDeleted = 0;

IF @TenantId IS NULL OR NOT EXISTS (SELECT 1 FROM tb_gs_Tenants WHERE Id = @TenantId AND IsDeleted = 0)
BEGIN
    SELECT Id, TenantName FROM tb_gs_Tenants WHERE IsDeleted = 0 ORDER BY TenantName;
    RAISERROR('Nothing added. Set @TenantId at the top of this script to the tenant you log in with.', 16, 1);
    RETURN;
END;

-- Fixed Ids mark these rows as sample data.
DECLARE @Plot1   uniqueidentifier = '5a3b1e00-0000-4000-a000-000000000101';
DECLARE @Plot2   uniqueidentifier = '5a3b1e00-0000-4000-a000-000000000102';
DECLARE @Booking uniqueidentifier = '5a3b1e00-0000-4000-a000-000000000201';
DECLARE @By      uniqueidentifier = '00000000-0000-0000-0000-000000000000';

IF EXISTS (SELECT 1 FROM tb_plot_Plots WHERE Id IN (@Plot1, @Plot2) AND (TenantId <> @TenantId OR IsDeleted = 1))
BEGIN
    RAISERROR('Nothing added. Sample rows already exist for another tenant or were deleted on screen: run 05_plot_sample_data_remove.sql first.', 16, 1);
    RETURN;
END;

-- Never attach sample receipts to a real customer.
IF EXISTS (SELECT 1 FROM tb_plot_Bookings WHERE TenantId = @TenantId AND ErcId = N'1440' AND IsDeleted = 0 AND Id <> @Booking)
BEGIN
    RAISERROR('Nothing added. ERC ID 1440 is already used by another booking.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

-- 1. Payment schemes (skipped when an active scheme already covers any of the same dates)
INSERT INTO tb_plot_PaymentSchemes
    (Id, SchemeName, EffectiveFrom, EffectiveTo, BookingMoneyPerKatha, DownPaymentPercent,
     InstallmentMonths, SurchargePercent, ExtraYears, IsActive, IsDeleted, CreatedById, CreatedDate, TenantId)
SELECT NEWID(), v.Name, v.FromDate, v.ToDate, v.Money, v.Pct, 36, 25, 2, 1, 0, @By, GETDATE(), @TenantId
FROM (VALUES
        (N'Booking up to 2022', CAST('20000101' AS datetime2), CAST('20221231' AS datetime2), 10000, 10),
        (N'Booking from 2023',  CAST('20230101' AS datetime2), CAST(NULL AS datetime2),       20000, 20)
     ) v (Name, FromDate, ToDate, Money, Pct)
WHERE NOT EXISTS (SELECT 1 FROM tb_plot_PaymentSchemes s
                  WHERE s.TenantId = @TenantId AND s.IsDeleted = 0 AND s.IsActive = 1
                    AND s.EffectiveFrom <= ISNULL(v.ToDate, '99991231')
                    AND ISNULL(s.EffectiveTo, '99991231') >= v.FromDate);

-- 2. Plots
INSERT INTO tb_plot_Plots
    (Id, ProjectName, BlockName, PlotNo, Katha, RatePerKatha, IsActive, IsDeleted, CreatedById, CreatedDate, TenantId)
SELECT v.Id, N'Sample Project', N'A', v.PlotNo, 5, 800000, 1, 0, @By, GETDATE(), @TenantId
FROM (VALUES (@Plot1, N'S-01'), (@Plot2, N'S-02')) v (Id, PlotNo)
WHERE NOT EXISTS (SELECT 1 FROM tb_plot_Plots p WHERE p.Id = v.Id);

-- 3. Booking (the workbook's customer)
IF NOT EXISTS (SELECT 1 FROM tb_plot_Bookings WHERE Id = @Booking)
    INSERT INTO tb_plot_Bookings
        (Id, ErcId, CustomerName, PlotId, SaleDate, Katha, RatePerKatha, BookingMoneyPerKatha,
         DownPaymentPercent, InstallmentMonths, SurchargePercent, ExtraYears,
         IsActive, IsDeleted, CreatedById, CreatedDate, TenantId)
    VALUES
        (@Booking, N'1440', N'MD. Forhad Hosen', @Plot1, '20230506', 5, 800000, 20000,
         20, 36, 25, 2,
         1, 0, @By, GETDATE(), @TenantId);

-- 4. Money receipts
INSERT INTO tb_plot_Collections
    (Id, PlotBookingId, ReceiptNo, ReceiptDate, Amount, PaymentMode, Remarks,
     IsActive, IsDeleted, CreatedById, CreatedDate, TenantId)
SELECT v.Id, @Booking, v.ReceiptNo, v.ReceiptDate, v.Amount, N'Cash', N'Sample data',
       1, 0, @By, GETDATE(), @TenantId
FROM (VALUES
        (CAST('5a3b1e00-0000-4000-a000-000000000301' AS uniqueidentifier), N'SAMPLE-1', CAST('20230506' AS datetime2), 655000),
        ('5a3b1e00-0000-4000-a000-000000000302', N'SAMPLE-2', '20240901', 95000),
        ('5a3b1e00-0000-4000-a000-000000000303', N'SAMPLE-3', '20250901', 40000)
     ) v (Id, ReceiptNo, ReceiptDate, Amount)
WHERE NOT EXISTS (SELECT 1 FROM tb_plot_Collections c WHERE c.Id = v.Id);

COMMIT TRANSACTION;

-- What the screens will now show for this tenant
SELECT SchemeName, EffectiveFrom, EffectiveTo, BookingMoneyPerKatha, DownPaymentPercent
FROM tb_plot_PaymentSchemes WHERE TenantId = @TenantId AND IsDeleted = 0 ORDER BY EffectiveFrom;

SELECT b.ErcId, b.CustomerName, p.ProjectName, p.PlotNo, b.Katha * b.RatePerKatha AS TotalValue,
       (SELECT SUM(c.Amount) FROM tb_plot_Collections c WHERE c.PlotBookingId = b.Id AND c.IsDeleted = 0) AS TotalReceived
FROM tb_plot_Bookings b JOIN tb_plot_Plots p ON p.Id = b.PlotId
WHERE b.Id = @Booking;
