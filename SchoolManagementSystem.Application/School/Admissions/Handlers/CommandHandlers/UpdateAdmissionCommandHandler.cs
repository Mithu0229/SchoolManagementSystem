using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Admissions.Commands;
using SchoolManagementSystem.Application.School.Admissions.Models;

namespace SchoolManagementSystem.Application.School.Admissions.Handlers.CommandHandlers;

public class UpdateAdmissionCommandHandler : IHttpRequestHandler<UpdateAdmissionCommand>
{
    private IUnitOfWork _unitOfWork;
    public UpdateAdmissionCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(UpdateAdmissionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request is null || request.Admission.Id == Guid.Empty) return Result.Fail<AdmissionResponse>(StatusCodes.Status406NotAcceptable);
            request.Admission.RollNo = request.Admission.RollNo.Trim();
            request.Admission.ClearUnselectedIds();
            var entity = await _unitOfWork.AdmissionRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Admission.Id);
            if (entity is null) return Result.Fail<AdmissionResponse>(StatusCodes.Status404NotFound);
            var duplicate = await _unitOfWork.AdmissionRepository.GetAllNoneDeleted()
                .Where(x => x.Id != request.Admission.Id && x.BranchId == request.Admission.BranchId && x.AcademicSessionId == request.Admission.AcademicSessionId && x.ClassId == request.Admission.ClassId && x.RollNo.ToLower() == request.Admission.RollNo.ToLower())
                .FirstOrDefaultAsync(cancellationToken);
            if (duplicate is not null) return Result.Fail(StatusCodes.Status409Conflict, "Admission roll already exists!");
            entity.AdmissionDate = request.Admission.AdmissionDate;
            entity.EffectiveDate = request.Admission.EffectiveDate;
            entity.StudentId = request.Admission.StudentId;
            entity.BranchId = request.Admission.BranchId;
            entity.AcademicSessionId = request.Admission.AcademicSessionId;
            entity.ClassId = request.Admission.ClassId;
            entity.SectionId = request.Admission.SectionId;
            entity.ShiftId = request.Admission.ShiftId;
            entity.GroupId = request.Admission.GroupId;
            entity.TeacherId = request.Admission.TeacherId;
            entity.RollNo = request.Admission.RollNo;
            entity.IsPassed = request.Admission.IsPassed;
            entity.IsCancelled = request.Admission.IsCancelled;
            entity.IsActive = request.Admission.IsActive;
            await _unitOfWork.AdmissionRepository.UpdateAsync(entity);

            // Apply a changed monthly fee to bills nothing has been collected on yet
            if (request.Admission.MonthlyFeeAmount > 0)
            {
                var monthlyFeeHeadId = new Guid("28A6E032-647D-40DC-B31D-0754FDE086E8");
                var unpaidBills = await _unitOfWork.BillMasterRepository.GetAllNoneDeleted()
                    .Include(x => x.Details)
                    .Where(x => x.AdmissionId == entity.Id && !x.IsPaid && x.CollectionAmount == 0)
                    .ToListAsync(cancellationToken);
                foreach (var bill in unpaidBills)
                {
                    var activeDetails = bill.Details.Where(d => !d.IsDeleted).ToList();
                    var monthlyDetails = activeDetails.Where(d => d.FeeHeadId == monthlyFeeHeadId).ToList();
                    if (monthlyDetails.Count == 0 || monthlyDetails.All(d => d.Amount == request.Admission.MonthlyFeeAmount)) continue;
                    foreach (var detail in monthlyDetails) detail.Amount = request.Admission.MonthlyFeeAmount;
                    bill.TotalAmount = activeDetails.Sum(d => d.Amount);
                    await _unitOfWork.BillMasterRepository.UpdateAsync(bill);
                }
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success(entity.Adapt<AdmissionResponse>(), "Admission " + AlertMessage.UpdateMessage);
        }
        catch (Exception ex) { return Result.Fail<AdmissionResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
