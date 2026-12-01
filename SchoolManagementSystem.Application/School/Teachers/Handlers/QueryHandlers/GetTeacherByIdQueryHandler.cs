using SchoolManagementSystem.Application.School.Teachers.Models;
using SchoolManagementSystem.Application.School.Teachers.Queries;

namespace SchoolManagementSystem.Application.School.Teachers.Handlers.QueryHandlers;

public class GetTeacherByIdQueryHandler : IHttpRequestHandler<GetTeacherByIdQuery>
{
    private IUnitOfWork _unitOfWork;
    public GetTeacherByIdQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
    public async Task<IResult> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.Id == Guid.Empty) return Result.Fail<TeacherResponse>(StatusCodes.Status406NotAcceptable);
            var result = await _unitOfWork.TeacherRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
            if (result is null) return Result.Fail<TeacherResponse>(StatusCodes.Status404NotFound);
            return Result.Success(result.Adapt<TeacherResponse>());
        }
        catch (Exception ex) { return Result.Fail<TeacherResponse>(StatusCodes.Status500InternalServerError, ex.Message); }
    }
}
