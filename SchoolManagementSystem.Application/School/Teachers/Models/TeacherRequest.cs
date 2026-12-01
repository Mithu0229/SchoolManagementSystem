namespace SchoolManagementSystem.Application.School.Teachers.Models;

public class TeacherRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ContactNumber { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}
