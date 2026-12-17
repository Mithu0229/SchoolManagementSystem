using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.BillMasters.Commands;
using SchoolManagementSystem.Application.School.BillMasters.Models;
using SchoolManagementSystem.Application.School.BillMasters.Queries;

namespace SchoolManagementSystem.API.Controllers;

public class BillMasterController : ProtectedBaseController
{
    [HttpPost("get-bill-master-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BillMasterResponse))]
    public async Task<IResult> GetBillMasterList([FromBody] PagedRequest request) => await Mediator.Send(new GetBillMasterListQuery() { PagedRequest = request });

    [HttpPost("get-paid-bill-list")]
    [HttpPost("paid-bill-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PaidBillResponse))]
    public async Task<IResult> GetPaidBillList([FromBody] PagedRequest request) => await Mediator.Send(new GetPaidBillListQuery() { PagedRequest = request });

    [HttpPost("get-student-bill-history-list")]
    [HttpPost("student-bill-history-list")]
    [HttpPost("student-bill-history")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResult<StudentBillHistoryResponse>))]
    public async Task<IResult> GetStudentBillHistoryList([FromBody] PagedRequest request) => await Mediator.Send(new GetStudentBillHistoryListQuery() { PagedRequest = request });

    [HttpPost("get-student-bill-history-summary")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentBillHistorySummaryResponse))]
    public async Task<IResult> GetStudentBillHistorySummary([FromBody] PagedRequest request) => await Mediator.Send(new GetStudentBillHistorySummaryQuery() { PagedRequest = request });

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BillMasterResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetBillMasterByIdQuery(id));

    [HttpPost("process-bill")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BillMasterResponse))]
    public async Task<IResult> ProcessBill([FromBody] ProcessBillRequest request) => await Mediator.Send(new InsertBillMasterCommand() { ProcessBill = request });

    [HttpPost("process-multi-month-bill")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MultiMonthBillCollectionResponse))]
    public async Task<IResult> ProcessMultiMonthBill([FromBody] MultiMonthBillCollectionRequest request) => await Mediator.Send(new MultiMonthBillCollectionCommand() { Request = request });

    [HttpPut("update-bill-master")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BillMasterResponse))]
    public async Task<IResult> Put([FromBody] BillMasterRequest request) => await Mediator.Send(new UpdateBillMasterCommand() { BillMaster = request });

    [HttpDelete("delete-bill-master/{id}")]
    public async Task<IResult> DeleteBillMaster(Guid id) => await Mediator.Send(new DeleteBillMasterCommand(id));

    [HttpGet("get-money-receipt/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MoneyReceiptResponse))]
    public async Task<IResult> GetMoneyReceipt(Guid id) => await Mediator.Send(new GetMoneyReceiptQuery(id));

    [HttpGet("get-voucher-money-receipt")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MoneyReceiptResponse))]
    public async Task<IResult> GetVoucherMoneyReceipt([FromQuery] string voucherNo, [FromQuery] string? stdCID = null) => await Mediator.Send(new GetVoucherMoneyReceiptQuery(voucherNo, stdCID));

    [HttpGet("get-multi-month-money-receipt/{voucherNo}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MultiMonthMoneyReceiptResponse))]
    public async Task<IResult> GetMultiMonthMoneyReceipt(string voucherNo) => await Mediator.Send(new GetMultiMonthMoneyReceiptQuery(voucherNo));

    [HttpGet("get-bill-master-dropdown")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<DropdownModel>))]
    public async Task<IResult> GetBillMasterDropdown() => await Mediator.Send(new GetBillMasterDropdownQuery());

    [HttpGet("get-fees-due-by-student/{studentId}/{month}/{year}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<FeesDueResponse>))]
    public async Task<IResult> GetFeesDueByStudentId(Guid studentId, int month, int year) => await Mediator.Send(new GetFeesDueByStudentIdQuery(studentId, month, year));

    [HttpGet("get-paid-fees-by-student/{studentId}/{isActive}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<PaidFeeResponse>))]
    public async Task<IResult> GetPaidFeesByStudentId(Guid studentId, bool isActive) => await Mediator.Send(new GetPaidFeesByStudentIdQuery(studentId, isActive));

    [HttpGet("get-fee-info-by-student/{studentId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FeeInfoResponse))]
    public async Task<IResult> GetFeeInfoByStudentId(Guid studentId) => await Mediator.Send(new GetFeeInfoByStudentIdQuery(studentId));

    [HttpGet("get-student-paid-bill-report/{studentId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MoneyReceiptResponse))]
    public async Task<IResult> GetStudentPaidBillReport(Guid studentId) => await Mediator.Send(new GetStudentPaidBillReportQuery(studentId));
}
