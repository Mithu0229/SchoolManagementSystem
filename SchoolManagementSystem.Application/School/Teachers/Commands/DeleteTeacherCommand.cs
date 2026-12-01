namespace SchoolManagementSystem.Application.School.Teachers.Commands;

public record DeleteTeacherCommand(Guid id) : IHttpRequest;
