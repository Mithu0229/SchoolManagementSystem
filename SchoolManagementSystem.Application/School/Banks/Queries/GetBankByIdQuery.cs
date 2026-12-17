namespace SchoolManagementSystem.Application.School.Banks.Queries;

public record GetBankByIdQuery(Guid Id) : IHttpRequest;
