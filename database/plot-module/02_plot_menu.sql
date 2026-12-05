/*
  Plot Management menu entries. Run after 01_plot_tables.sql. Safe to run more than once.

  To show the menu to a role straight away, put that role's Id in @RoleId below
  (SELECT Id, * FROM tb_gs_Roles). Otherwise leave it NULL and grant the menus
  from the Role screen.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @RoleId uniqueidentifier = NULL;

DECLARE @Root uniqueidentifier = '9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000001';

DECLARE @Menu TABLE (Id uniqueidentifier, Name nvarchar(100), Icon nvarchar(100), Url nvarchar(200),
                     SortingOrder int, ParentId uniqueidentifier, MenuType int);

INSERT INTO @Menu VALUES
    (@Root,                                  N'Plot Management',        N'pi pi-map',        N'/plot',                    20, NULL,  5),
    ('9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000002', N'Payment Scheme Setting', N'pi pi-cog',        N'/plot/payment-scheme',      1, @Root, 1),
    ('9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000003', N'Plot Setup',             N'pi pi-th-large',   N'/plot/setup',               2, @Root, 1),
    ('9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000004', N'Plot Booking',           N'pi pi-user-plus',  N'/plot/booking',             3, @Root, 1),
    ('9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000005', N'Plot Collection',        N'pi pi-money-bill', N'/plot/collection',          4, @Root, 1),
    ('9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000006', N'Credit Realization',     N'pi pi-calculator', N'/plot/credit-realization',  5, @Root, 1),
    ('9a1f0c10-7b1e-4c5e-9d8a-2f6b1e000007', N'Plot Ledger',            N'pi pi-book',       N'/plot/ledger',              6, @Root, 1);

BEGIN TRANSACTION;

-- MenuAccessType 3 = Both. Parent row is first, so the self-reference is satisfied.
INSERT INTO tb_gs_Sitemaps (Id, IsActive, IsDeleted, CreatedById, CreatedDate, Name, FavIcon, PageUrl,
                            SortingOrder, ParentId, IsFeature, IsSidebarmenu, MenuType, MenuAccessType)
SELECT m.Id, 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(), m.Name, m.Icon, m.Url,
       m.SortingOrder, m.ParentId, 0, 1, m.MenuType, 3
FROM @Menu m
WHERE NOT EXISTS (SELECT 1 FROM tb_gs_Sitemaps s WHERE s.Id = m.Id);

-- Grant the child menus only: sp_GetUserWiseMenuPermission adds the parent itself,
-- and a grant on the parent too would list "Plot Management" twice.
IF @RoleId IS NOT NULL
    INSERT INTO tb_gs_RoleMenus (Id, IsActive, IsDeleted, CreatedById, CreatedDate, RoleId, SitemapId,
                                 CanView, CanAdd, CanEdit, CanDelete, CanPreview, CanExport, CanPrint)
    SELECT NEWID(), 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(), @RoleId, m.Id,
           1, 1, 1, 1, 1, 1, 1
    FROM @Menu m
    WHERE m.ParentId IS NOT NULL
      AND NOT EXISTS (SELECT 1 FROM tb_gs_RoleMenus r
                      WHERE r.RoleId = @RoleId AND r.SitemapId = m.Id AND r.IsDeleted = 0);

COMMIT TRANSACTION;
