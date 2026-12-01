using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Teachers.Commands;
using SchoolManagementSystem.Application.School.Teachers.Models;

namespace SchoolManagementSystem.Application.School.Teachers.Handlers.CommandHandlers;

public class UpdateTeacherCommandHandler : IHttpRequestHandler<UpdateTeacherCommand>
{
    private IUnitOfWork _unitOfWork;
    public UpdateTeacherCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request is null || request.Teacher.Id == Guid.Empty) return Result.Fail<TeacherResponse>(StatusCodes.Status406NotAcceptable);
            request.Teacher.Name = request.Teacher.Name.Trim();
            request.Teacher.ContactNumber = request.Teacher.ContactNumber.Trim();
            request.Teacher.Address = request.Teacher.Address?.Trim();
            var entity = await _unitOfWork.TeacherRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Teacher.Id);
            if (entity is null) return Result.Fail<TeacherResponse>(StatusCodes.Status404NotFound);
            var duplicate = await _unitOfWork.TeacherRepository.GetAllNoneDeleted()
                .Where(x => x.Id != request.Teacher.Id && x.Name.ToLower() == request.Teacher.Name.ToLower() && x.ContactNumber.ToLower() == request.Teacher.ContactNumber.ToLower())
                .FirstOrDefaultAsync(cancellationToken);
            if (duplicate is not null) return Result.Fail(StatusCodes.Status409Conflict, "Teacher already exists!");
            entity.Name = request.Teacher.Name;
            entity.ContactNumber = request.Teacher.ContactNumber;
            entity.Address = request.Teacher.Address;
            entity.IsActive = request.Teacher.IsActive;
            await _unitOfWork.TeacherRepository.UpdateAsync(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success(entity.Adapt<TeacherResponse>(), "Teacher " + AlertMessage.UpdateMessage);
        }
        catch (Exception ex) { return Result.Fail<TeacherResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
