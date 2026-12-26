using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Admissions.Commands;

namespace SchoolManagementSystem.Application.School.Admissions.Handlers.CommandHandlers;

public class DeleteAdmissionCommandHandler : IHttpRequestHandler<DeleteAdmissionCommand>
{
    private IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public DeleteAdmissionCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }
    public async Task<IResult> Handle(DeleteAdmissionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.id == Guid.Empty) return Result.Fail<string>(StatusCodes.Status406NotAcceptable);
            var entity = await _unitOfWork.AdmissionRepository.GetSingleNoneDeletedAsync(x => x.Id == request.id);
            if (entity is null) return Result.Fail<string>(StatusCodes.Status404NotFound);

            // Every admission gets monthly bills when it is saved, so only collected money blocks the delete.
            var hasPayment =
                await _unitOfWork.BillMasterRepository.GetAllNoneDeleted(true, true)
                    .AnyAsync(x => x.AdmissionId == entity.Id && (x.IsPaid || x.CollectionAmount > 0), cancellationToken)
                || await _unitOfWork.FeeCollectionRepository.GetAllNoneDeleted(true, true)
                    .AnyAsync(x => x.AdmissionId == entity.Id && !x.IsCancelled && x.PaidAmount > 0, cancellationToken)
                || await _unitOfWork.StudentFeeLedgerRepository.GetAllNoneDeleted(true, true)
                    .AnyAsync(x => x.AdmissionId == entity.Id && !x.IsCancelled && x.CollectionAmount > 0, cancellationToken);
            if (hasPayment)
                return Result.Fail<string>(StatusCodes.Status409Conflict, "This admission cannot be deleted because a bill payment has already been made.");

            // Remove the unpaid bills with the admission, otherwise they stay behind as dues.
            var bills = await _unitOfWork.BillMasterRepository.GetAllNoneDeleted(false, true)
                .Where(x => x.AdmissionId == entity.Id)
                .ToListAsync(cancellationToken);
            // Flag the rows instead of using DeleteAsync: that one removes these entities from the table.
            var deletedDate = DateTime.UtcNow;
            foreach (var bill in bills)
            {
                MarkDeleted(bill, deletedDate);
                await _unitOfWork.BillMasterRepository.UpdateAsync(bill);
            }

            MarkDeleted(entity, deletedDate);
            await _unitOfWork.AdmissionRepository.UpdateAsync(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success("Succefully deleted");
        }
        catch (Exception ex) { return Result.Fail<string>(StatusCodes.Status500InternalServerError, ex.Message); }
    }

    private void MarkDeleted(AuditableEntity entity, DateTime deletedDate)
    {
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedById = _currentUserService.UserId;
        entity.DeletedDate = deletedDate;
    }
}
