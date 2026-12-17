using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Banks.Models;
using SchoolManagementSystem.Application.School.Banks.Queries;

namespace SchoolManagementSystem.Application.School.Banks.Handlers.QueryHandlers;

public class GetBankListQueryHandler : IHttpRequestHandler<GetBankListQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetBankListQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetBankListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var pagedRequest = request.PagedRequest ?? new PagedRequest();
            var query = _unitOfWork.BankRepository.GetAllNoneDeleted(true);
            if (!string.IsNullOrWhiteSpace(pagedRequest.Search))
            {
                var search = pagedRequest.Search.Trim().ToLower();
                query = query.Where(x => x.BankName.ToLower().Contains(search)
                    || (x.BranchName != null && x.BranchName.ToLower().Contains(search))
                    || (x.AccountNo != null && x.AccountNo.ToLower().Contains(search))
                    || (x.AccountName != null && x.AccountName.ToLower().Contains(search)));
            }
            var totalRecord = await query.CountAsync(cancellationToken);
            if (pagedRequest.Page > 0 && pagedRequest.PageSize > 0) query = query.Skip((pagedRequest.Page - 1) * pagedRequest.PageSize).Take(pagedRequest.PageSize);
            var items = await query.Select(x => new BankResponse
            {
                Id = x.Id,
                BankName = x.BankName,
                BranchName = x.BranchName,
                AccountNo = x.AccountNo,
                AccountName = x.AccountName,
                RoutingNo = x.RoutingNo,
                IsActive = x.IsActive
            }).ToListAsync(cancellationToken);
            return Result.Success(new PagedResult<BankResponse> { Items = items, TotalRecord = totalRecord, Page = pagedRequest.Page, PageSize = pagedRequest.PageSize });
        }
        catch (Exception ex) { return Result.Fail<IList<BankResponse>>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
