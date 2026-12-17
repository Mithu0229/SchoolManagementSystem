namespace SchoolManagementSystem.Application.School.Banks.Commands;

public record DeleteBankCommand(Guid id) : IHttpRequest;
