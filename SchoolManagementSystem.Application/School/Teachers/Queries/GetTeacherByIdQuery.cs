namespace SchoolManagementSystem.Application.School.Teachers.Queries;

public record GetTeacherByIdQuery(Guid Id) : IHttpRequest;
