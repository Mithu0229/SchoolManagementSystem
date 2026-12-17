/*
  Creates tb_sch_Banks (if missing) and adds the Bank menu item under the Master parent menu in tb_gs_Sitemaps.
  Safe to run more than once.

  To grant the Bank menu to a role straight away, set @RoleId below
  (SELECT Id, RoleName FROM tb_gs_Roles). Otherwise leave NULL and assign from the Role screen.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @RoleId uniqueidentifier = NULL;
DECLARE @BankSitemapId uniqueidentifier = 'b1a2c3d4-0001-4000-8000-000000000001';

IF OBJECT_ID(N'dbo.tb_sch_Banks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tb_sch_Banks (
        Id uniqueidentifier NOT NULL PRIMARY KEY,
        BankName nvarchar(150) NOT NULL,
        BranchName nvarchar(150) NULL,
        AccountNo nvarchar(100) NULL,
        AccountName nvarchar(150) NULL,
        RoutingNo nvarchar(50) NULL,
        IsActive bit NOT NULL DEFAULT(1),
        IsDeleted bit NOT NULL DEFAULT(0),
        CreatedById uniqueidentifier NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
        CreatedDate datetime2 NOT NULL DEFAULT(GETDATE()),
        UpdatedById uniqueidentifier NULL,
        UpdatedDate datetime2 NULL
    );
END

DECLARE @MasterParentId uniqueidentifier = (
    SELECT TOP 1 Id
    FROM dbo.tb_gs_Sitemaps
    WHERE IsDeleted = 0
      AND ParentId IS NULL
      AND Name LIKE N'%Master%'
    ORDER BY SortingOrder ASC
);

IF @MasterParentId IS NOT NULL
BEGIN
    DECLARE @NextSort int = ISNULL((
        SELECT MAX(SortingOrder) + 1
        FROM dbo.tb_gs_Sitemaps
        WHERE ParentId = @MasterParentId AND IsDeleted = 0
    ), 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.tb_gs_Sitemaps WHERE (Id = @BankSitemapId OR PageUrl = N'/bank') AND IsDeleted = 0)
    BEGIN
        INSERT INTO dbo.tb_gs_Sitemaps (
            Id, IsActive, IsDeleted, CreatedById, CreatedDate,
            Name, FavIcon, PageUrl, SortingOrder, ParentId,
            IsFeature, IsSidebarmenu, MenuType, MenuAccessType
        )
        VALUES (
            @BankSitemapId, 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(),
            N'Bank', N'pi pi-building', N'/bank', @NextSort, @MasterParentId,
            0, 1, 1, 3
        );
    END

    DECLARE @TargetSitemapId uniqueidentifier = (
        SELECT TOP 1 Id FROM dbo.tb_gs_Sitemaps WHERE PageUrl = N'/bank' AND IsDeleted = 0
    );

    IF @RoleId IS NOT NULL AND @TargetSitemapId IS NOT NULL
    BEGIN
        INSERT INTO dbo.tb_gs_RoleMenus (
            Id, IsActive, IsDeleted, CreatedById, CreatedDate,
            RoleId, SitemapId, CanView, CanAdd, CanEdit, CanDelete, CanPreview, CanExport, CanPrint
        )
        SELECT NEWID(), 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(),
               @RoleId, @TargetSitemapId, 1, 1, 1, 1, 1, 1, 1
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.tb_gs_RoleMenus
            WHERE RoleId = @RoleId AND SitemapId = @TargetSitemapId AND IsDeleted = 0
        );
    END
END
