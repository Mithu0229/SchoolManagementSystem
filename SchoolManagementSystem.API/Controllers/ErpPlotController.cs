using SchoolManagementSystem.Application.School.Plots;

namespace SchoolManagementSystem.API.Controllers;

/// <summary>Principal Group ERP data kept in ERP_CustomerPlots, ERP_LedgerSummaries and ERP_LedgerLines.</summary>
public class ErpPlotController : ProtectedBaseController
{
    /// <summary>Reads the three ERP APIs and saves them, without duplicates, into the ERP_ tables.</summary>
    [HttpPost("sync")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ErpSyncResult))]
    public async Task<IResult> Sync() => await Mediator.Send(new SyncErpDataCommand());

    [HttpGet("dropdown")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<ErpCustomerOption>))]
    public async Task<IResult> Dropdown() => await Mediator.Send(new GetErpCustomerDropdownQuery());

    [HttpGet("{customerId:long}/statement")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotStatementResponse))]
    public async Task<IResult> Statement(long customerId) => await Mediator.Send(new GetErpPlotStatementQuery(customerId));
}
