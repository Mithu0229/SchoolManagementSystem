using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Admissions.Models;
using SchoolManagementSystem.Application.School.Admissions.Queries;

namespace SchoolManagementSystem.Application.School.Admissions.Handlers.QueryHandlers;

public class GetAdmissionListQueryHandler : IHttpRequestHandler<GetAdmissionListQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetAdmissionListQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetAdmissionListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var pagedRequest = request.PagedRequest ?? new PagedRequest();
            var query = _unitOfWork.AdmissionRepository.GetAllNoneDeleted(true);
            if (!string.IsNullOrWhiteSpace(pagedRequest.Search))
            {
                var search = pagedRequest.Search.Trim().ToLower();
                query = query.Where(x => x.RollNo.ToLower().Contains(search)
                    || (x.Student.FullName != null && x.Student.FullName.ToLower().Contains(search))
                    || x.Student.StdCID.ToLower().Contains(search)
                    || (x.Teacher != null && x.Teacher.Name.ToLower().Contains(search)));
            }
            var totalRecord = await query.CountAsync(cancellationToken);
            // Default order: newest admissions first (a clicked column overrides it)
            query = query.OrderByDescending(x => x.AdmissionDate).ThenBy(x => x.Id);
            // Monthly fee is not stored on Admission; it lives on the monthly bills created at admission time
            var monthlyFeeHeadId = new Guid("28A6E032-647D-40DC-B31D-0754FDE086E8");
            var bills = _unitOfWork.BillMasterRepository.GetAllNoneDeleted(true);
            var items = await query.Select(x => new AdmissionResponse
            {
                Id = x.Id,
                AdmissionDate = x.AdmissionDate,
                EffectiveDate = x.EffectiveDate,
                StdCID = x.Student.StdCID,
                StudentId = x.StudentId,
                StudentName = x.Student.FullName,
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
            })
                .ApplySorting(pagedRequest.SortColumn, pagedRequest.SortDirection)
                .ApplyPaging(pagedRequest)
                .ToListAsync(cancellationToken);
            return Result.Success(new PagedResult<AdmissionResponse> { Items = items, TotalRecord = totalRecord, Page = pagedRequest.Page, PageSize = pagedRequest.PageSize });
        }
        catch (Exception ex) { return Result.Fail<IList<AdmissionResponse>>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
