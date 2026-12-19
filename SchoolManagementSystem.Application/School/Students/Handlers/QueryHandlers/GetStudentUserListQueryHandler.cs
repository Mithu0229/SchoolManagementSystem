using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Shifts.Models;
using SchoolManagementSystem.Application.School.Students.Models;
using SchoolManagementSystem.Application.School.Students.Queries;

namespace SchoolManagementSystem.Application.School.Students.Handlers.QueryHandlers;

public class GetStudentUserListQueryHandler : IHttpRequestHandler<GetStudentUserListQuery>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentUserListQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IResult> Handle(GetStudentUserListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var query = from s in _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(false,true)
                        join c in _unitOfWork.AcademicClassRepository.GetAllNoneDeleted(false, true) on s.ApplicationForClass equals c.Id.ToString() into sc
                        from c in sc.DefaultIfEmpty()
                        join u in _unitOfWork.UserRepository.GetAllNoneDeleted(false, true) on s.Id equals u.StudentId into su
                        from u in su.DefaultIfEmpty()
                        select new StudentUserResponse
                        {
                            StudentId = s.Id,
                            StdCID = s.StdCID,
                            FullName = s.FullName,
                            StudentPhone = s.StudentPhone,
                            StudentEmail = s.StudentEmail,
                            IsActive = u != null ? u.IsActive : false,
                            UserId = u != null ? u.Id : Guid.Empty,
                            ClassName = c != null ? c.ClassName : s.ApplicationForClass
                        };

            if (!string.IsNullOrEmpty(request.PagedRequest.Search))
            {
                var search = request.PagedRequest.Search.ToLower();
                query = query.Where(x => x.FullName.ToLower().Contains(search) || x.StudentEmail.ToLower().Contains(search) ||
                                        x.StudentPhone.ToLower().Contains(search) ||
                                         x.StdCID.ToLower().Contains(search));
            }

            // Status filter (Active / Inactive) from the table's filter dropdown
            var statusFilter = request.PagedRequest.Filters?
                .FirstOrDefault(f => f.Field != null && f.Field.Equals("IsActive", StringComparison.OrdinalIgnoreCase));
            if (statusFilter?.Value != null && bool.TryParse(statusFilter.Value.ToString(), out var isActive))
            {
                query = query.Where(x => x.IsActive == isActive);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            //var items = await query
            //    .OrderBy(x => x.FullName)
            //    .Skip((request.PagedRequest.Page - 1) * (int)request.PagedRequest.PageSize)
            //    .Take((int)request.PagedRequest.PageSize)
            //    .ToListAsync(cancellationToken);

            var totalRecord = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(x => x.FullName) // default: by name
                .ApplySorting(request.PagedRequest.SortColumn, request.PagedRequest.SortDirection)
                .ApplyPaging(request.PagedRequest)
                .ToListAsync(cancellationToken);
            //return Result.Success(new PagedResult<StudentUserResponse> { Items = items, TotalRecord = totalRecord, Page = pagedRequest.Page, PageSize = pagedRequest.PageSize });
            return Result.Success(new PagedResult<StudentUserResponse> { Items = items, TotalRecord = totalCount, Page = request.PagedRequest.Page, PageSize = request.PagedRequest.PageSize });
        }
        catch (Exception ex)
        {
            return Result.Fail<PagedResult<StudentUserResponse>>(StatusCodes.Status500InternalServerError);
        }
    }
}
