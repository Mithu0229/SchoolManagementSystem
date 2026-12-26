using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Admissions.Commands;
using SchoolManagementSystem.Application.School.Admissions.Helpers;
using SchoolManagementSystem.Application.School.Admissions.Models;
using SchoolManagementSystem.Application.School.BillMasters.Models;
using System.Security.Cryptography;

namespace SchoolManagementSystem.Application.School.Admissions.Handlers.CommandHandlers;

public class InsertAdmissionCommandHandler : IHttpRequestHandler<InsertAdmissionCommand>
{
    private IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    public InsertAdmissionCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }
    public async Task<IResult> Handle(InsertAdmissionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var student = await _unitOfWork.AdmissionRepository.GetAllNoneDeleted(false, true)
                .Where(x => x.BranchId == request.Admission.BranchId && x.StudentId == request.Admission.StudentId
                    && x.AcademicSessionId == request.Admission.AcademicSessionId)
                .FirstOrDefaultAsync(cancellationToken);
            if(student != null)
            {
                return Result.Fail<AdmissionResponse>(StatusCodes.Status403Forbidden, "Admission already exists for this academic session");
            }

            request.Admission.ClearUnselectedIds();
            var entity = request.Admission.Adapt<Admission>();
            entity.Id = Guid.NewGuid(); 
            await _unitOfWork.AdmissionRepository.AddAsync(entity);
            
            if (request.Admission.MonthlyFeeAmount > 0)
            {
                var accademicSession = await _unitOfWork.AcademicSessionRepository.GetAllNoneDeleted(false, true)
                    .Where(x => x.Id == request.Admission.AcademicSessionId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (accademicSession == null)
                {
                    return Result.Fail<AdmissionResponse>(StatusCodes.Status404NotFound, "Academic session not found");
                }

                // entry bill for every month from EffectiveDate (or academic session FromDate) to ToDate
                var now = DateTime.Now;
                var startDate = request.Admission.EffectiveDate ?? accademicSession.FromDate;
                var monthCursor = new DateTime(startDate.Year, startDate.Month, 1);
                var lastMonth = new DateTime(accademicSession.ToDate.Year, accademicSession.ToDate.Month, 1);
                int voucherSeq = 0;

                for (; monthCursor <= lastMonth; monthCursor = monthCursor.AddMonths(1))
                {
                    voucherSeq++;
                    var bill = new BillMaster
                    {
                        Id = Guid.NewGuid(),
                        AdmissionId = entity.Id,
                        BillMonth = monthCursor.Month,
                        BillYear = monthCursor.Year,
                        TotalAmount = request.Admission.MonthlyFeeAmount,
                        IsActive = false,
                        Details = new List<BillDetail>(),
                        VoucherNo = voucherSeq.ToString(),
                        CreatedDate = new DateTime(monthCursor.Year, monthCursor.Month, 1, now.Hour, now.Minute, now.Second)
                    };


                    // 6. Create BillDetails from each bill master

                    var billDetail = new BillDetail
                    {
                        Id = Guid.NewGuid(),
                        BillMasterId = bill.Id,
                        FeeTemplateDetailId = Guid.Empty,
                        FeeHeadId = Guid.Parse("28A6E032-647D-40DC-B31D-0754FDE086E8"),//monthly fee head
                        Amount = request.Admission.MonthlyFeeAmount,
                        
                    };
                    bill.Details.Add(billDetail);
                    await _unitOfWork.BillMasterRepository.AddAsync(bill);
                }
            }
            await _unitOfWork.CommitAsync(cancellationToken);

            var saveMessage = "Admission " + AlertMessage.SaveMessage;

            // The admission is already saved here, so a mail problem must not be reported as "not saved".
            try
            {
                var problem = await SendConfirmationEmailAsync(entity.StudentId, request.Admission.ClassId, cancellationToken);
                if (problem != null)
                {
                    saveMessage += " " + problem;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send admission confirmation email: {ex.Message}");
                saveMessage += " The confirmation email could not be sent.";
            }

            return Result.Success(entity.Adapt<AdmissionResponse>(), saveMessage);
        }
        catch (Exception ex)
        {
            var message = ex.InnerException?.Message ?? ex.Message;

            return Result.Fail<AdmissionResponse>(
                StatusCodes.Status500InternalServerError,
                $"Error: {message}"
            );
        }
    }

    /// <summary>
    /// Mails the portal login to the guardian. Returns why nothing was sent, or null when it was sent.
    /// </summary>
    private async Task<string?> SendConfirmationEmailAsync(Guid studentId, Guid classId, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(false, true)
            .Include(x => x.GuardianInfo)
            .FirstOrDefaultAsync(x => x.Id == studentId, cancellationToken);
        if (student == null)
        {
            return "No email sent: student not found.";
        }

        var email = new[] { student.StudentEmail, student.GuardianInfo?.FatherEmail, student.GuardianInfo?.MotherEmail }
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        if (email == null)
        {
            return "No email sent: the student has no email address.";
        }

        var user = await _unitOfWork.UserRepository.GetAllNoneDeleted(false, true)
            .FirstOrDefaultAsync(x => x.StudentId == studentId, cancellationToken);
        if (user == null)
        {
            return "No email sent: the student has no portal account.";
        }

        var className = await _unitOfWork.AcademicClassRepository.GetAllNoneDeleted(true, true)
            .Where(x => x.Id == classId)
            .Select(x => x.ClassName)
            .FirstOrDefaultAsync(cancellationToken);

        // A new student's account is still inactive: activate it with a temporary password.
        // A returning student keeps the password they already use.
        var password = student.StudentTemp ?? "";
        

        var loginId = string.IsNullOrEmpty(student.StdCID) ? user.Email : student.StdCID;

        await _emailService.SendEmailWithAttachmentAsync(
            email,
            AdmissionConfirmationEmailBuilder.Subject,
            AdmissionConfirmationEmailBuilder.BuildBody(student.FullName, className, loginId, password, student.GuardianInfo.FatherName),
            Array.Empty<byte>(),
            string.Empty);

        return null;
    }



}
