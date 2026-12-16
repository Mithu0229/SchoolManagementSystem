namespace SchoolManagementSystem.Application.School.Students.Models;

public class StudentByStdCIDResponse
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? StdCID { get; set; }
    /// <summary>Academic Class the student applied for (StudentInfo.ApplicationForClass).</summary>
    public Guid? ClassId { get; set; }
}
