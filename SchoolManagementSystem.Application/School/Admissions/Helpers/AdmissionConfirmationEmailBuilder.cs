using System.Net;

namespace SchoolManagementSystem.Application.School.Admissions.Helpers;

public static class AdmissionConfirmationEmailBuilder
{
    public const string Subject = "Admission Confirmed - Edugates Integrated School";
    public const string PortalUrl = "https://sms.edugateserp.com/login";

    public static string BuildBody(string? studentName, string? className, string? loginId, string password,string father)
    {
        var name = WebUtility.HtmlEncode(studentName?.Trim());
        var classText = WebUtility.HtmlEncode(className);
        var id = WebUtility.HtmlEncode(loginId);
        var temporaryPassword = WebUtility.HtmlEncode(password);

        return $@"
<p>Assalamu Alaikum, {father},</p>

<p>Alhamdulillah! <strong>{name}</strong>’s admission to <strong>{classText}</strong> is confirmed. Welcome to the EIS family.</p>

<p>
    Student Portal: <a href=""{PortalUrl}"">{PortalUrl}</a><br>
    Login ID: <strong>{id}</strong><br>
    Temporary Password: <strong>{temporaryPassword}</strong>
</p>

<p>Please change the password after your first login and keep it private. For help, call 01902-440022.</p>

<p>-EIS Admission Office</p>";
    }
}
