namespace SchoolManagementSystem.Application.School.Banks.Queries;

public record GetBankListQuery : IHttpRequest
{
    public PagedRequest PagedRequest { get; set; }
}
