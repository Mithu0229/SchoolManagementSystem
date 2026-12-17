using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Banks.Commands;
using SchoolManagementSystem.Application.School.Banks.Models;

namespace SchoolManagementSystem.Application.School.Banks.Handlers.CommandHandlers;

public class UpdateBankCommandHandler : IHttpRequestHandler<UpdateBankCommand>
{
    private IUnitOfWork _unitOfWork;
    public UpdateBankCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request is null || request.Bank.Id == Guid.Empty) return Result.Fail<BankResponse>(StatusCodes.Status406NotAcceptable);
            request.Bank.BankName = request.Bank.BankName.Trim();
            request.Bank.BranchName = request.Bank.BranchName?.Trim();
            request.Bank.AccountNo = request.Bank.AccountNo?.Trim();
            request.Bank.AccountName = request.Bank.AccountName?.Trim();
            request.Bank.RoutingNo = request.Bank.RoutingNo?.Trim();

            var entity = await _unitOfWork.BankRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Bank.Id);
            if (entity is null) return Result.Fail<BankResponse>(StatusCodes.Status404NotFound);

            var duplicate = await _unitOfWork.BankRepository.GetAllNoneDeleted()
                .Where(x => x.Id != request.Bank.Id
                    && x.BankName.ToLower() == request.Bank.BankName.ToLower()
                    && (x.AccountNo ?? "") == (request.Bank.AccountNo ?? ""))
                .FirstOrDefaultAsync(cancellationToken);
            if (duplicate is not null) return Result.Fail(StatusCodes.Status409Conflict, "Bank already exists!");

            entity.BankName = request.Bank.BankName;
            entity.BranchName = request.Bank.BranchName;
            entity.AccountNo = request.Bank.AccountNo;
            entity.AccountName = request.Bank.AccountName;
            entity.RoutingNo = request.Bank.RoutingNo;
            entity.IsActive = request.Bank.IsActive;

            await _unitOfWork.BankRepository.UpdateAsync(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success(entity.Adapt<BankResponse>(), "Bank " + AlertMessage.UpdateMessage);
        }
        catch (Exception ex) { return Result.Fail<BankResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
