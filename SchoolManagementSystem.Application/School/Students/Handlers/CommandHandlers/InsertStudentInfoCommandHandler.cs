using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Students.Commands;
using SchoolManagementSystem.Application.School.Students.Helpers;
using SchoolManagementSystem.Application.School.Students.Models;
using SchoolManagementSystem.Domain.Entities.Students;

namespace SchoolManagementSystem.Application.School.Students.Handlers.CommandHandlers;

public class InsertStudentInfoCommandHandler : IHttpRequestHandler<InsertStudentInfoCommand>
{
    private IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;

    public InsertStudentInfoCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _emailService = emailService;
    }

    public async Task<IResult> Handle(InsertStudentInfoCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request is null)
            {
                return Result.Fail<StudentInfoResponse>(StatusCodes.Status406NotAcceptable);
            }
            var id = Guid.NewGuid();

            // Online registration is anonymous, so there is no tenant in the token. Take it from the
            // class applied for; without a tenant nobody can edit or delete the student later.
            var tenantId = _currentUserService.TenantId;
            if (tenantId == null && Guid.TryParse(request.StudentInfo?.ApplicationForClass, out var classId))
            {
                tenantId = await _unitOfWork.AcademicClassRepository.GetAllNoneDeleted(true, true)
                    .Where(x => x.Id == classId)
                    .Select(x => x.TenantId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (request.StudentInfo != null)
            {
                var user = new User()
                {
                    Id = Guid.NewGuid(),
                    FirstName = request.StudentInfo.FullName!,
                    LastName = request.StudentInfo.FullName!,
                    Email = StudentUserHelper.BuildLoginEmail(request.StudentInfo.FullName!),
                    Password = request.StudentInfo.FullName,
                    UserType = Domain.Enums.UserTypes.Student,
                    PhoneNumber = request.StudentInfo.StudentPhone!,
                    IsActive = false,
                    StudentId = id,
                    TenantId = tenantId

                };

                // The login email is built from the name and must be unique; number repeated names.
                var loginEmail = user.Email;
                for (var n = 2; await _unitOfWork.UserRepository.GetAllNoneDeleted(true, true)
                         .AnyAsync(x => x.Email == user.Email, cancellationToken); n++)
                {
                    user.Email = loginEmail.Replace("@", n + "@");
                }
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Email);
                await _unitOfWork.UserRepository.AddAsync(user);
            }

            var studentInfo = request.StudentInfo.Adapt<StudentInfo>();
            studentInfo.Id = id;
            studentInfo.TenantId = tenantId;

            // Generate unique Student Custom ID (STD-0000001, STD-0000002, ...)
            //var lastStudent = await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted()
            //    .Where(x => x.StdCID != null && x.StdCID != "")
            //    .OrderByDescending(x => x.StdCID)
            //    .FirstOrDefaultAsync(cancellationToken);

            //int nextNumber = 1;
            //if (lastStudent != null && lastStudent.StdCID.StartsWith("STD-"))
            //{
            //    if (int.TryParse(lastStudent.StdCID.Substring(4), out int lastNumber))
            //    {
            //        nextNumber = lastNumber + 1;
            //    }
            //}
            var datePrefix = DateTime.Now.ToString("yyyyMMdd");
            var existingTodayCodes = await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(true, true)
                .Where(x => x.StdCID != null && x.StdCID.StartsWith(datePrefix) && x.StdCID.Length == datePrefix.Length + 2)
                .Select(x => x.StdCID!)
                .ToListAsync(cancellationToken);

            int nextSerial = 1;
            foreach (var code in existingTodayCodes)
            {
                if (int.TryParse(code.Substring(datePrefix.Length), out int seq) && seq >= nextSerial)
                {
                    nextSerial = seq + 1;
                }
            }

            studentInfo.StdCID = $"{datePrefix}{nextSerial:D2}";
            // Keep incrementing until the code is unique (e.g. concurrent saves or Excel bulk import).
            while (await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(true, true).AnyAsync(x => x.StdCID == studentInfo.StdCID, cancellationToken))
            {
                nextSerial++;
                studentInfo.StdCID = $"{datePrefix}{nextSerial:D2}";
            }
            studentInfo.IsActive = false;
            await _unitOfWork.StudentInfoRepository.AddAsync(studentInfo);
            await _unitOfWork.CommitAsync();
            var response = studentInfo.Adapt<StudentInfoResponse>();

            // Generate PDF and send email
            try
            {
                //var classFor =await _unitOfWork.AcademicClassRepository.GetSingleAsync(x => x.Id == Guid.Parse(studentInfo.ApplicationForClass));
                var classFor =await _unitOfWork.AcademicClassRepository.GetAllNoneDeleted(false,true).FirstOrDefaultAsync (x => x.Id == Guid.Parse(studentInfo.ApplicationForClass));
                if(classFor != null) { studentInfo.ApplicationForClass = classFor.ClassName; }

                var pdfBytes = StudentApplicationPdfBuilder.GeneratePdf(studentInfo);
                
                string targetEmail = !string.IsNullOrEmpty(request.StudentInfo.StudentEmail) 
                    ? request.StudentInfo.StudentEmail 
                    : (!string.IsNullOrEmpty(request.StudentInfo.GuardianInfo?.FatherEmail) 
                        ? request.StudentInfo.GuardianInfo.FatherEmail 
                        : null);

                if (!string.IsNullOrEmpty(targetEmail))
                {
                    await _emailService.SendEmailWithAttachmentAsync(
                        targetEmail,
                        "Admission Application - Edugates Integrated School",
                        "<h1>Welcome to Edugates Integrated School!</h1><p>Please find your admission application attached.</p>",
                        pdfBytes,
                        "AdmissionApplication.pdf"
                    );
                }
            }
            catch (Exception ex)
            {
                // Log exception if needed, but don't fail the request since student was created
                Console.WriteLine($"Failed to send email: {ex.Message}");
            }

            return Result.Success(response, StatusCodes.Status201Created);
        }
        catch (Exception)
        {
            throw;
        }
    }
}
