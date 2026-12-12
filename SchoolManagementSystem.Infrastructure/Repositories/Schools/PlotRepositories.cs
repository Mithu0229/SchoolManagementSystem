using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Plots.Repositories;

namespace SchoolManagementSystem.Infrastructure.Repositories.Schools;

public class PlotPaymentSchemeRepository : GenericRepository<PlotPaymentScheme>, IPlotPaymentSchemeRepository
{
    public PlotPaymentSchemeRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}

public class PlotRepository : GenericRepository<Plot>, IPlotRepository
{
    public PlotRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}

public class PlotBookingRepository : GenericRepository<PlotBooking>, IPlotBookingRepository
{
    public PlotBookingRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}

public class PlotCollectionRepository : GenericRepository<PlotCollection>, IPlotCollectionRepository
{
    public PlotCollectionRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}

public class ErpCustomerPlotRepository : GenericRepository<ErpCustomerPlot>, IErpCustomerPlotRepository
{
    public ErpCustomerPlotRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}

public class ErpLedgerSummaryRepository : GenericRepository<ErpLedgerSummary>, IErpLedgerSummaryRepository
{
    public ErpLedgerSummaryRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}

public class ErpLedgerLineRepository : GenericRepository<ErpLedgerLine>, IErpLedgerLineRepository
{
    public ErpLedgerLineRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService) { }
}
