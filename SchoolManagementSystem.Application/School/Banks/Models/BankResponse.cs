namespace SchoolManagementSystem.Application.School.Banks.Models;

public class BankResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string? BranchName { get; set; }
    public string? AccountNo { get; set; }
    public string? AccountName { get; set; }
    public string? RoutingNo { get; set; }
    public bool IsActive { get; set; }
}
