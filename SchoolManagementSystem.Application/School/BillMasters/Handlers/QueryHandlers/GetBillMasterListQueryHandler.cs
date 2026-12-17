using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.BillMasters.Models;
using SchoolManagementSystem.Application.School.BillMasters.Queries;

namespace SchoolManagementSystem.Application.School.BillMasters.Handlers.QueryHandlers;

public class GetBillMasterListQueryHandler : IHttpRequestHandler<GetBillMasterListQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetBillMasterListQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetBillMasterListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var pagedRequest = request.PagedRequest ?? new PagedRequest();
            var query = _unitOfWork.BillMasterRepository.GetAllNoneDeleted(false, true).Where(x => !x.IsPaid);
            
            // Filter out future months
            //int currentYear = DateTime.Now.Year;
            //int currentMonth = DateTime.Now.Month;
            //query = query.Where(x => x.BillYear < currentYear || (x.BillYear == currentYear && x.BillMonth <= currentMonth));

            if (!string.IsNullOrWhiteSpace(pagedRequest.Search))
            {
                var search = pagedRequest.Search.Trim().ToLower();

                // Month numbers whose name matches the text, e.g. "jan" -> 1, "ju" -> 6, 7
                var monthMatches = Enumerable.Range(1, 12)
                    .Where(m => System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat
                        .GetMonthName(m).ToLower().Contains(search))
                    .ToList();

                query = query.Where(x =>
                    (x.Admission != null && x.Admission.Student.StdCID.ToLower().Contains(search)) ||
                    (x.Admission != null && x.Admission.Student.FullName != null && x.Admission.Student.FullName.ToLower().Contains(search)) ||
                    (x.Admission != null && x.Admission.RollNo.ToLower().Contains(search)) ||
                    x.BillMonth.ToString().Contains(search) ||
                    monthMatches.Contains(x.BillMonth) ||
                    x.BillYear.ToString().Contains(search) ||
                    x.TotalAmount.ToString().Contains(search));
            }
            var totalRecord = await query.CountAsync(cancellationToken);
            query = query.OrderByDescending(x => x.CreatedDate);
            
            
            var items = await query.Select(x => new BillMasterResponse
            {
                Id = x.Id,
                AdmissionId = x.AdmissionId,
                StdCID = x.Admission.Student.StdCID,
                StudentName = x.Admission.Student.FullName,
                AdmissionRollNo = x.Admission != null ? x.Admission.RollNo : null,
                BillMonth = x.BillMonth,
                BillYear = x.BillYear,
                TotalAmount = x.TotalAmount,
                PartialAmount = x.CollectionAmount,
                IsPaid = x.IsPaid,
                IsActive = x.IsActive
            })
                // "Month" column shows MonthName; sort it by the month number
                .ApplySorting(string.Equals(pagedRequest.SortColumn, "MonthName", StringComparison.OrdinalIgnoreCase) ? "BillMonth" : pagedRequest.SortColumn, pagedRequest.SortDirection)
                .ApplyPaging(pagedRequest)
                .ToListAsync(cancellationToken);
            return Result.Success(new PagedResult<BillMasterResponse> { Items = items, TotalRecord = totalRecord, Page = pagedRequest.Page, PageSize = pagedRequest.PageSize });
        }
        catch (Exception ex) { return Result.Fail<IList<BillMasterResponse>>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
