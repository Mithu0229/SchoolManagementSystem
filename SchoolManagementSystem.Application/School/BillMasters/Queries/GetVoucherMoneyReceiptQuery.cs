namespace SchoolManagementSystem.Application.School.BillMasters.Queries;

public record GetVoucherMoneyReceiptQuery(string VoucherNo, string? StdCID = null) : IHttpRequest;
