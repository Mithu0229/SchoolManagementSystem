/*
  Permanently removes the sample plots, booking and receipts added by 04_plot_sample_data.sql,
  including any further receipts or bookings you entered on screen against plots S-01 and S-02.
  Payment schemes are kept: they are your real booking rules (delete them on screen if not wanted).
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Plot1 uniqueidentifier = '5a3b1e00-0000-4000-a000-000000000101';
DECLARE @Plot2 uniqueidentifier = '5a3b1e00-0000-4000-a000-000000000102';

BEGIN TRANSACTION;

DELETE c FROM tb_plot_Collections c
    JOIN tb_plot_Bookings b ON b.Id = c.PlotBookingId
    WHERE b.PlotId IN (@Plot1, @Plot2);

DELETE FROM tb_plot_Bookings WHERE PlotId IN (@Plot1, @Plot2);

DELETE FROM tb_plot_Plots WHERE Id IN (@Plot1, @Plot2);

COMMIT TRANSACTION;
