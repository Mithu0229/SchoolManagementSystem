namespace SchoolManagementSystem.Application.School.FeeTemplates.Models;

public class FeeTemplateRequest
{
    public Guid Id { get; set; }
    public string TemplateName { get; set; }
    public Guid ClassId { get; set; }
    public Guid? GroupId { get; set; }
    public Guid? ShiftId { get; set; }
    public bool IsActive { get; set; }
    public IList<FeeTemplateDetailRequest> Details { get; set; } = new List<FeeTemplateDetailRequest>();

    // The form sends an all-zero id for a dropdown left unselected; stored as is it breaks the foreign key.
    public void ClearUnselectedIds()
    {
        if (GroupId == Guid.Empty) GroupId = null;
        if (ShiftId == Guid.Empty) ShiftId = null;
    }
}

public class FeeTemplateDetailRequest
{
    public Guid Id { get; set; }
    public Guid FeeHeadId { get; set; }
    public decimal Amount { get; set; }
}
