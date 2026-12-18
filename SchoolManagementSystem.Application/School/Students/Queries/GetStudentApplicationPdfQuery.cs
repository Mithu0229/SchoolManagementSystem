namespace SchoolManagementSystem.Application.School.Students.Queries;

public record GetStudentApplicationPdfQuery(Guid StudentId) : IHttpRequest;
