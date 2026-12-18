namespace SchoolManagementSystem.Application.School.Students.Models;

public class StudentApplicationPdfResponse
{
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "application/pdf";
    public string FileName { get; set; } = "StudentApplication.pdf";
}
