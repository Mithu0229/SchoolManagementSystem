using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Banks.Commands;
using SchoolManagementSystem.Application.School.Banks.Models;

namespace SchoolManagementSystem.Application.School.Banks.Handlers.CommandHandlers;

public class InsertBankCommandHandler : IHttpRequestHandler<InsertBankCommand>
{
    private IUnitOfWork _unitOfWork;
    public InsertBankCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(InsertBankCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request is null) return Result.Fail<BankResponse>(StatusCodes.Status406NotAcceptable);
            request.Bank.BankName = request.Bank.BankName.Trim();
            request.Bank.BranchName = request.Bank.BranchName?.Trim();
            request.Bank.AccountNo = request.Bank.AccountNo?.Trim();
            request.Bank.AccountName = request.Bank.AccountName?.Trim();
            request.Bank.RoutingNo = request.Bank.RoutingNo?.Trim();

            var duplicate = await _unitOfWork.BankRepository.GetAllNoneDeleted()
                .Where(x => x.BankName.ToLower() == request.Bank.BankName.ToLower()
                    && (x.AccountNo ?? "") == (request.Bank.AccountNo ?? ""))
                .FirstOrDefaultAsync(cancellationToken);
            if (duplicate is not null) return Result.Fail(StatusCodes.Status409Conflict, "Bank already exists!");

            var entity = request.Bank.Adapt<Bank>();
            await _unitOfWork.BankRepository.AddAsync(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success(entity.Adapt<BankResponse>(), "Bank " + AlertMessage.SaveMessage);
        }
        catch (Exception ex) { return Result.Fail<BankResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
