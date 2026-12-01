namespace SchoolManagementSystem.Application.School.Teachers.Queries;

public record GetTeacherListQuery : IHttpRequest
{
    public PagedRequest PagedRequest { get; set; }
}
