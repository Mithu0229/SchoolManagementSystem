using System.Net;

namespace SchoolManagementSystem.Application.School.Students.Helpers;

public static class StudentAdmissionEmailBuilder
{
    public const string Subject = "Admission Application - Edugates Integrated School";

    public static string BuildBody(string? studentName, string? studentId, string father)
    {
        var name = WebUtility.HtmlEncode(studentName?.Trim());
        var id = WebUtility.HtmlEncode(studentId);

        return $@"
<p>Assalamu Alaikum, {father},</p>

<p>JazakAllahu Khairan for choosing Edugates Integrated School for <strong>{name}</strong>. We have received your application. {name}’s Student ID is <strong>{id}</strong>, and the details are in the attached PDF.</p>

<p>To confirm admission:</p>

<ol>
    <li>
        Pay minimum BDT 5000/- by next 7 days
        <ul>
            <li>bKash: Education Fees &gt; Edugates Integrated School &gt; enter Student ID (and share the payment receipt to WhatsApp/Email)</li>
        </ul>
    </li>
    <li>Or visit our campus: House-34, Road-8, Block-H, Mirpur-2, Dhaka.</li>
</ol>

<p>Once payment is verified, we will confirm the admission and send you student portal login details, In Sha Allah. Need help? Call/WhatsApp 01902-440022.</p>

<p>May Allah bless your child with beneficial knowledge. Ameen.</p>

<p>-EIS Admission Office</p>";
    }
}
