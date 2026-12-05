BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    CREATE TABLE [tb_plot_PaymentSchemes] (
        [Id] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedById] uniqueidentifier NULL,
        [DeletedDate] datetime2 NULL,
        [CreatedById] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT (GETDATE()),
        [ModifiedById] uniqueidentifier NULL,
        [ModifiedDate] datetime2 NULL,
        [SchemeName] nvarchar(150) NOT NULL,
        [EffectiveFrom] datetime2 NOT NULL,
        [EffectiveTo] datetime2 NULL,
        [BookingMoneyPerKatha] decimal(18,2) NOT NULL,
        [DownPaymentPercent] decimal(5,2) NOT NULL,
        [InstallmentMonths] int NOT NULL,
        [SurchargePercent] decimal(5,2) NOT NULL,
        [ExtraYears] int NOT NULL,
        [TenantId] uniqueidentifier NULL,
        CONSTRAINT [PK_tb_plot_PaymentSchemes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    CREATE TABLE [tb_plot_Plots] (
        [Id] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedById] uniqueidentifier NULL,
        [DeletedDate] datetime2 NULL,
        [CreatedById] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT (GETDATE()),
        [ModifiedById] uniqueidentifier NULL,
        [ModifiedDate] datetime2 NULL,
        [ProjectName] nvarchar(150) NOT NULL,
        [BlockName] nvarchar(50) NULL,
        [PlotNo] nvarchar(50) NOT NULL,
        [Katha] decimal(10,2) NOT NULL,
        [RatePerKatha] decimal(18,2) NOT NULL,
        [TenantId] uniqueidentifier NULL,
        CONSTRAINT [PK_tb_plot_Plots] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    CREATE TABLE [tb_plot_Bookings] (
        [Id] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedById] uniqueidentifier NULL,
        [DeletedDate] datetime2 NULL,
        [CreatedById] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT (GETDATE()),
        [ModifiedById] uniqueidentifier NULL,
        [ModifiedDate] datetime2 NULL,
        [ErcId] nvarchar(50) NOT NULL,
        [CustomerName] nvarchar(150) NOT NULL,
        [Mobile] nvarchar(30) NULL,
        [Address] nvarchar(300) NULL,
        [PlotId] uniqueidentifier NOT NULL,
        [SaleDate] datetime2 NOT NULL,
        [Katha] decimal(10,2) NOT NULL,
        [RatePerKatha] decimal(18,2) NOT NULL,
        [BookingMoneyPerKatha] decimal(18,2) NOT NULL,
        [DownPaymentPercent] decimal(5,2) NOT NULL,
        [InstallmentMonths] int NOT NULL,
        [SurchargePercent] decimal(5,2) NOT NULL,
        [ExtraYears] int NOT NULL,
        [TenantId] uniqueidentifier NULL,
        CONSTRAINT [PK_tb_plot_Bookings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tb_plot_Bookings_tb_plot_Plots_PlotId] FOREIGN KEY ([PlotId]) REFERENCES [tb_plot_Plots] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    CREATE TABLE [tb_plot_Collections] (
        [Id] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedById] uniqueidentifier NULL,
        [DeletedDate] datetime2 NULL,
        [CreatedById] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT (GETDATE()),
        [ModifiedById] uniqueidentifier NULL,
        [ModifiedDate] datetime2 NULL,
        [PlotBookingId] uniqueidentifier NOT NULL,
        [ReceiptNo] nvarchar(50) NOT NULL,
        [ReceiptDate] datetime2 NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentMode] nvarchar(30) NULL,
        [Remarks] nvarchar(300) NULL,
        [TenantId] uniqueidentifier NULL,
        CONSTRAINT [PK_tb_plot_Collections] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tb_plot_Collections_tb_plot_Bookings_PlotBookingId] FOREIGN KEY ([PlotBookingId]) REFERENCES [tb_plot_Bookings] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tb_plot_Bookings_PlotId] ON [tb_plot_Bookings] ([PlotId]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tb_plot_Bookings_TenantId_ErcId] ON [tb_plot_Bookings] ([TenantId], [ErcId]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    CREATE INDEX [IX_tb_plot_Collections_PlotBookingId] ON [tb_plot_Collections] ([PlotBookingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tb_plot_Collections_TenantId_ReceiptNo] ON [tb_plot_Collections] ([TenantId], [ReceiptNo]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tb_plot_Plots_TenantId_ProjectName_BlockName_PlotNo] ON [tb_plot_Plots] ([TenantId], [ProjectName], [BlockName], [PlotNo]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205083555_AddPlotModule'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205083555_AddPlotModule', N'9.0.0');
END;

COMMIT;
GO

