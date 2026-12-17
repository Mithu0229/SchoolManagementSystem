using SchoolManagementSystem.API.Helpers;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Banks.Commands;
using SchoolManagementSystem.Application.School.Banks.Models;
using SchoolManagementSystem.Application.School.Banks.Queries;

namespace SchoolManagementSystem.API.Controllers;

public class BankController : ProtectedBaseController
{
    [HttpPost("get-bank-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankResponse))]
    public async Task<IResult> GetBankList([FromBody] PagedRequest request) => await Mediator.Send(new GetBankListQuery() { PagedRequest = request });

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetBankByIdQuery(id));

    [HttpPost("save-bank")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankResponse))]
    public async Task<IResult> Post([FromBody] BankRequest request) => await Mediator.Send(new InsertBankCommand() { Bank = request });

    [HttpPut("update-bank")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankResponse))]
    public async Task<IResult> Put([FromBody] BankRequest request) => await Mediator.Send(new UpdateBankCommand() { Bank = request });

    [HttpDelete("delete-bank/{id}")]
    public async Task<IResult> DeleteBank(Guid id) => await Mediator.Send(new DeleteBankCommand(id));

    [HttpGet("get-bank-dropdown")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<DropdownModel>))]
    public async Task<IResult> GetBankDropdown() => await Mediator.Send(new GetBankDropdownQuery());
}
