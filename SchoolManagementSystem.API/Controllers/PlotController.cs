using SchoolManagementSystem.Application.School.Plots;

namespace SchoolManagementSystem.API.Controllers;

public class PlotController : ProtectedBaseController
{
    [HttpPost("get-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotResponse))]
    public async Task<IResult> GetList([FromBody] PagedRequest request) => await Mediator.Send(new GetPlotListQuery(request));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetPlotByIdQuery(id));

    [HttpPost("save")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotResponse))]
    public async Task<IResult> Save([FromBody] PlotRequest request) => await Mediator.Send(new SavePlotCommand(request, false));

    [HttpPut("update")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotResponse))]
    public async Task<IResult> Update([FromBody] PlotRequest request) => await Mediator.Send(new SavePlotCommand(request, true));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IResult> Delete(Guid id) => await Mediator.Send(new DeletePlotCommand(id));

    [HttpGet("dropdown")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<PlotDropdownResponse>))]
    public async Task<IResult> Dropdown([FromQuery] Guid? includeId) => await Mediator.Send(new GetPlotDropdownQuery(includeId));
}
