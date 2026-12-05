using SchoolManagementSystem.Application.School.Plots;

namespace SchoolManagementSystem.API.Controllers;

public class PlotBookingController : ProtectedBaseController
{
    [HttpPost("get-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotBookingResponse))]
    public async Task<IResult> GetList([FromBody] PagedRequest request) => await Mediator.Send(new GetPlotBookingListQuery(request));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotBookingResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetPlotBookingByIdQuery(id));

    [HttpPost("save")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotBookingResponse))]
    public async Task<IResult> Save([FromBody] PlotBookingRequest request) => await Mediator.Send(new SavePlotBookingCommand(request, false));

    [HttpPut("update")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotBookingResponse))]
    public async Task<IResult> Update([FromBody] PlotBookingRequest request) => await Mediator.Send(new SavePlotBookingCommand(request, true));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IResult> Delete(Guid id) => await Mediator.Send(new DeletePlotBookingCommand(id));

    [HttpGet("dropdown")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<DropdownModel>))]
    public async Task<IResult> Dropdown() => await Mediator.Send(new GetPlotBookingDropdownQuery());

    [HttpGet("{id:guid}/statement")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotStatementResponse))]
    public async Task<IResult> Statement(Guid id) => await Mediator.Send(new GetPlotStatementQuery(id));
}
