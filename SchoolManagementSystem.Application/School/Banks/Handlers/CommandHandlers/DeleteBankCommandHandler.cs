using SchoolManagementSystem.Application.School.Banks.Commands;

namespace SchoolManagementSystem.Application.School.Banks.Handlers.CommandHandlers;

public class DeleteBankCommandHandler : IHttpRequestHandler<DeleteBankCommand>
{
    private IUnitOfWork _unitOfWork;
    public DeleteBankCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(DeleteBankCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.id == Guid.Empty) return Result.Fail<string>(StatusCodes.Status406NotAcceptable);
            var entity = await _unitOfWork.BankRepository.GetSingleNoneDeletedAsync(x => x.Id == request.id);
            if (entity is null) return Result.Fail<string>(StatusCodes.Status404NotFound);
            await _unitOfWork.BankRepository.InstantDeleteWithDeactivate(entity);
            return Result.Success("Succefully deleted");
        }
        catch (Exception ex) { return Result.Fail<string>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
