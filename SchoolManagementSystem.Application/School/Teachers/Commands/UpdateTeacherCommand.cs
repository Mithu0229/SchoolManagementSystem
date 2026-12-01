using SchoolManagementSystem.Application.School.Teachers.Models;

namespace SchoolManagementSystem.Application.School.Teachers.Commands;

public class UpdateTeacherCommand : IHttpRequest
{
    public TeacherRequest Teacher { get; set; }
}
