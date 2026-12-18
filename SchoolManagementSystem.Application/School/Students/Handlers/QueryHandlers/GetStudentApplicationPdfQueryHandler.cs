using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Students.Helpers;
using SchoolManagementSystem.Application.School.Students.Models;
using SchoolManagementSystem.Application.School.Students.Queries;

namespace SchoolManagementSystem.Application.School.Students.Handlers.QueryHandlers;

public class GetStudentApplicationPdfQueryHandler : IHttpRequestHandler<GetStudentApplicationPdfQuery>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentApplicationPdfQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IResult> Handle(GetStudentApplicationPdfQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.StudentId == Guid.Empty)
                return Result.Fail<StudentApplicationPdfResponse>(StatusCodes.Status406NotAcceptable, "Invalid student id.");

            var studentInfo = await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(false, true)
                .Include(x => x.GuardianInfo)
                .Include(x => x.LocalGuardianInfo)
                .FirstOrDefaultAsync(x => x.Id == request.StudentId, cancellationToken);

            if (studentInfo is null)
                return Result.Fail<StudentApplicationPdfResponse>(StatusCodes.Status404NotFound, "Student not found.");

            if (Guid.TryParse(studentInfo.ApplicationForClass, out var classId))
            {
                var classFor = await _unitOfWork.AcademicClassRepository.GetAllNoneDeleted(false, true)
                    .FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
                if (classFor != null)
                {
                    studentInfo.ApplicationForClass = classFor.ClassName;
                }
            }

            var pdfBytes = StudentApplicationPdfBuilder.GeneratePdf(studentInfo);
            var safeCode = string.IsNullOrWhiteSpace(studentInfo.StdCID) ? studentInfo.Id.ToString() : studentInfo.StdCID;

            return Result.Success(new StudentApplicationPdfResponse
            {
                Content = pdfBytes,
                ContentType = "application/pdf",
                FileName = $"StudentApplication_{safeCode}.pdf"
            });
        }
        catch (Exception ex)
        {
            return Result.Fail<StudentApplicationPdfResponse>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}
