using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Teachers.Models;
using SchoolManagementSystem.Application.School.Teachers.Queries;

namespace SchoolManagementSystem.Application.School.Teachers.Handlers.QueryHandlers;

public class GetTeacherListQueryHandler : IHttpRequestHandler<GetTeacherListQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetTeacherListQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetTeacherListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var pagedRequest = request.PagedRequest ?? new PagedRequest();
            var query = _unitOfWork.TeacherRepository.GetAllNoneDeleted(true);
            if (!string.IsNullOrWhiteSpace(pagedRequest.Search))
            {
                var search = pagedRequest.Search.Trim().ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(search)
                    || x.ContactNumber.ToLower().Contains(search)
                    || (x.Address != null && x.Address.ToLower().Contains(search)));
            }
            var totalRecord = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(x => x.CreatedDate) // default: newest first
                .Select(x => new TeacherResponse
            {
                Id = x.Id,
                Name = x.Name,
                ContactNumber = x.ContactNumber,
                Address = x.Address,
                IsActive = x.IsActive
            })
                .ApplySorting(pagedRequest.SortColumn, pagedRequest.SortDirection)
                .ApplyPaging(pagedRequest)
                .ToListAsync(cancellationToken);
            return Result.Success(new PagedResult<TeacherResponse> { Items = items, TotalRecord = totalRecord, Page = pagedRequest.Page, PageSize = pagedRequest.PageSize });
        }
        catch (Exception ex) { return Result.Fail<IList<TeacherResponse>>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
