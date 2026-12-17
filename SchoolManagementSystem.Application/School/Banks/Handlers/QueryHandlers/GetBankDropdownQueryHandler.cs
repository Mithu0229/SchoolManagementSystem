using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Banks.Queries;

namespace SchoolManagementSystem.Application.School.Banks.Handlers.QueryHandlers;

public class GetBankDropdownQueryHandler : IHttpRequestHandler<GetBankDropdownQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetBankDropdownQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetBankDropdownQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var items = await _unitOfWork.BankRepository.GetAllNoneDeleted(true)
                .Where(x => x.IsActive)
                .OrderBy(x => x.BankName)
                .Select(x => new DropdownModel
                {
                    Id = x.Id,
                    Name = string.IsNullOrWhiteSpace(x.AccountNo) ? x.BankName : $"{x.BankName} ({x.AccountNo})"
                })
                .ToListAsync(cancellationToken);
            return Result.Success(items);
        }
        catch (Exception ex) { return Result.Fail<List<DropdownModel>>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
