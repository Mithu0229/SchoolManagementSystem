using SchoolManagementSystem.Application.School.Plots;

namespace SchoolManagementSystem.API.Controllers;

public class PlotCollectionController : ProtectedBaseController
{
    [HttpPost("get-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotCollectionResponse))]
    public async Task<IResult> GetList([FromBody] PagedRequest request) => await Mediator.Send(new GetPlotCollectionListQuery(request));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotCollectionResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetPlotCollectionByIdQuery(id));

    [HttpPost("save")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotCollectionResponse))]
    public async Task<IResult> Save([FromBody] PlotCollectionRequest request) => await Mediator.Send(new SavePlotCollectionCommand(request, false));

    [HttpPut("update")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotCollectionResponse))]
    public async Task<IResult> Update([FromBody] PlotCollectionRequest request) => await Mediator.Send(new SavePlotCollectionCommand(request, true));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IResult> Delete(Guid id) => await Mediator.Send(new DeletePlotCollectionCommand(id));
}
