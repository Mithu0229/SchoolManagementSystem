namespace SchoolManagementSystem.Application.School.Plots.Repositories;

public interface IPlotPaymentSchemeRepository : IGenericRepository<PlotPaymentScheme>
{
}

public interface IPlotRepository : IGenericRepository<Plot>
{
}

public interface IPlotBookingRepository : IGenericRepository<PlotBooking>
{
}

public interface IPlotCollectionRepository : IGenericRepository<PlotCollection>
{
}

public interface IErpCustomerPlotRepository : IGenericRepository<ErpCustomerPlot>
{
}

public interface IErpLedgerSummaryRepository : IGenericRepository<ErpLedgerSummary>
{
}

public interface IErpLedgerLineRepository : IGenericRepository<ErpLedgerLine>
{
}
