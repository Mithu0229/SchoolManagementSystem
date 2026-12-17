using SchoolManagementSystem.Application.School.Banks.Models;

namespace SchoolManagementSystem.Application.School.Banks.Commands;

public class InsertBankCommand : IHttpRequest
{
    public BankRequest Bank { get; set; }
}
