using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Admissions.Models;
using SchoolManagementSystem.Application.School.Admissions.Queries;

namespace SchoolManagementSystem.Application.School.Admissions.Handlers.QueryHandlers;

public class GetAdmissionByIdQueryHandler : IHttpRequestHandler<GetAdmissionByIdQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetAdmissionByIdQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetAdmissionByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.Id == Guid.Empty) return Result.Fail<AdmissionResponse>(StatusCodes.Status406NotAcceptable);
            var monthlyFeeHeadId = new Guid("28A6E032-647D-40DC-B31D-0754FDE086E8");
            var bills = _unitOfWork.BillMasterRepository.GetAllNoneDeleted(true);
            var response = await _unitOfWork.AdmissionRepository.GetAllNoneDeleted(true).Where(x => x.Id == request.Id).Select(x => new AdmissionResponse
            {
                Id = x.Id,
                StdCID = x.Student.StdCID,
                AdmissionDate = x.AdmissionDate,
                EffectiveDate = x.EffectiveDate,
                StudentId = x.StudentId,
                StudentName = x.Student.FullName,//.StudentName,
                BranchId = x.BranchId,
                BranchName = x.Branch.BranchName,
                AcademicSessionId = x.AcademicSessionId,
                SessionName = x.AcademicSession.SessionName,
                ClassId = x.ClassId,
                ClassName = x.Class.ClassName,
                SectionId = x.SectionId,
                SectionName = x.Section == null ? null : x.Section.SectionName,
                ShiftId = x.ShiftId,
                ShiftName = x.Shift == null ? null : x.Shift.ShiftName,
                GroupId = x.GroupId,
                GroupName = x.Group == null ? null : x.Group.GroupName,
                TeacherId = x.TeacherId,
                TeacherName = x.Teacher == null ? null : x.Teacher.Name,
                RollNo = x.RollNo,
                MonthlyFeeAmount = bills
                    .Where(b => b.AdmissionId == x.Id)
                    .OrderBy(b => b.BillYear).ThenBy(b => b.BillMonth)
                    .SelectMany(b => b.Details.Where(d => !d.IsDeleted && d.FeeHeadId == monthlyFeeHeadId))
                    .Select(d => (decimal?)d.Amount)
                    .FirstOrDefault() ?? 0,
                IsPassed = x.IsPassed,
                IsCancelled = x.IsCancelled,
                IsActive = x.IsActive
            }).FirstOrDefaultAsync(cancellationToken);
            if (response is null) return Result.Fail<AdmissionResponse>(StatusCodes.Status404NotFound);
            return Result.Success(response);
        }
        catch (Exception ex) { return Result.Fail<AdmissionResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
