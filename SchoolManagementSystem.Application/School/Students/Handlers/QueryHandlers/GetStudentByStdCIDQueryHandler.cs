using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Students.Models;
using SchoolManagementSystem.Application.School.Students.Queries;

namespace SchoolManagementSystem.Application.School.Students.Handlers.QueryHandlers;

public class GetStudentByStdCIDQueryHandler : IHttpRequestHandler<GetStudentByStdCIDQuery>
{
    private IUnitOfWork _unitOfWork;

    public GetStudentByStdCIDQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IResult> Handle(GetStudentByStdCIDQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.StdCID))
            {
                return Result.Fail<StudentByStdCIDResponse>(StatusCodes.Status400BadRequest, "StdCID is required.");
            }

            var student = await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(false,true)
                .Where(x => x.StdCID == request.StdCID)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.StdCID,
                    x.ApplicationForClass
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (student == null)
            {
                return Result.Fail<StudentByStdCIDResponse>(StatusCodes.Status404NotFound, "Student not found.");
            }

            // ApplicationForClass stores the AcademicClass Id (from the class dropdown)
            Guid? classId = Guid.TryParse(student.ApplicationForClass, out var parsedClassId) ? parsedClassId : null;

            return Result.Success(new StudentByStdCIDResponse
            {
                Id = student.Id,
                FullName = student.FullName,
                StdCID = student.StdCID,
                ClassId = classId
            });
        }
        catch (Exception ex)
        {
            return Result.Fail<StudentByStdCIDResponse>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}
