namespace SchoolManagementSystem.Domain.Entities;

public class Bank : AuditableEntity
{
    public required string BankName { get; set; }
    public string? BranchName { get; set; }
    public string? AccountNo { get; set; }
    public string? AccountName { get; set; }
    public string? RoutingNo { get; set; }
}
