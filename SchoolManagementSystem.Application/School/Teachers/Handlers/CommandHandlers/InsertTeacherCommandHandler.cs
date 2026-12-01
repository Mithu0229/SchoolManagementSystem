using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Teachers.Commands;
using SchoolManagementSystem.Application.School.Teachers.Models;

namespace SchoolManagementSystem.Application.School.Teachers.Handlers.CommandHandlers;

public class InsertTeacherCommandHandler : IHttpRequestHandler<InsertTeacherCommand>
{
    private IUnitOfWork _unitOfWork;
    public InsertTeacherCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(InsertTeacherCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request is null) return Result.Fail<TeacherResponse>(StatusCodes.Status406NotAcceptable);
            request.Teacher.Name = request.Teacher.Name.Trim();
            request.Teacher.ContactNumber = request.Teacher.ContactNumber.Trim();
            request.Teacher.Address = request.Teacher.Address?.Trim();
            var duplicate = await _unitOfWork.TeacherRepository.GetAllNoneDeleted()
                .Where(x => x.Name.ToLower() == request.Teacher.Name.ToLower() && x.ContactNumber.ToLower() == request.Teacher.ContactNumber.ToLower())
                .FirstOrDefaultAsync(cancellationToken);
            if (duplicate is not null) return Result.Fail(StatusCodes.Status409Conflict, "Teacher already exists!");
            var entity = request.Teacher.Adapt<Teacher>();
            await _unitOfWork.TeacherRepository.AddAsync(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success(entity.Adapt<TeacherResponse>(), "Teacher " + AlertMessage.SaveMessage);
        }
        catch (Exception ex) { return Result.Fail<TeacherResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
