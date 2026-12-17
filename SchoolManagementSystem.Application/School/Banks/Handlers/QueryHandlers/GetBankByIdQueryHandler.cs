using SchoolManagementSystem.Application.School.Banks.Models;
using SchoolManagementSystem.Application.School.Banks.Queries;

namespace SchoolManagementSystem.Application.School.Banks.Handlers.QueryHandlers;

public class GetBankByIdQueryHandler : IHttpRequestHandler<GetBankByIdQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetBankByIdQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetBankByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.Id == Guid.Empty) return Result.Fail<BankResponse>(StatusCodes.Status406NotAcceptable);
            var result = await _unitOfWork.BankRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
            if (result is null) return Result.Fail<BankResponse>(StatusCodes.Status404NotFound);
            return Result.Success(result.Adapt<BankResponse>());
        }
        catch (Exception ex) { return Result.Fail<BankResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
