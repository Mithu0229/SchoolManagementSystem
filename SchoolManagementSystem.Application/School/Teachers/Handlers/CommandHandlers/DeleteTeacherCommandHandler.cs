using SchoolManagementSystem.Application.School.Teachers.Commands;

namespace SchoolManagementSystem.Application.School.Teachers.Handlers.CommandHandlers;

public class DeleteTeacherCommandHandler : IHttpRequestHandler<DeleteTeacherCommand>
{
    private IUnitOfWork _unitOfWork;
    public DeleteTeacherCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(DeleteTeacherCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.id == Guid.Empty) return Result.Fail<string>(StatusCodes.Status406NotAcceptable);
            var entity = await _unitOfWork.TeacherRepository.GetSingleNoneDeletedAsync(x => x.Id == request.id);
            if (entity is null) return Result.Fail<string>(StatusCodes.Status404NotFound);
            if (!await _unitOfWork.TeacherRepository.InstantDeleteWithDeactivate(entity))
                return Result.Fail<string>(StatusCodes.Status500InternalServerError, "The record could not be deleted.");
            return Result.Success("Succefully deleted");
        }
        catch (Exception ex) { return Result.Fail<string>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
