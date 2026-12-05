using SchoolManagementSystem.Application.School.Plots;

namespace SchoolManagementSystem.API.Controllers;

public class PlotPaymentSchemeController : ProtectedBaseController
{
    [HttpPost("get-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotPaymentSchemeResponse))]
    public async Task<IResult> GetList([FromBody] PagedRequest request) => await Mediator.Send(new GetPlotPaymentSchemeListQuery(request));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotPaymentSchemeResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetPlotPaymentSchemeByIdQuery(id));

    [HttpPost("save")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotPaymentSchemeResponse))]
    public async Task<IResult> Save([FromBody] PlotPaymentSchemeRequest request) => await Mediator.Send(new SavePlotPaymentSchemeCommand(request, false));

    [HttpPut("update")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotPaymentSchemeResponse))]
    public async Task<IResult> Update([FromBody] PlotPaymentSchemeRequest request) => await Mediator.Send(new SavePlotPaymentSchemeCommand(request, true));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IResult> Delete(Guid id) => await Mediator.Send(new DeletePlotPaymentSchemeCommand(id));

    [HttpGet("resolve")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlotPaymentSchemeResponse))]
    public async Task<IResult> Resolve([FromQuery] DateTime saleDate) => await Mediator.Send(new ResolvePlotPaymentSchemeQuery(saleDate));
}
