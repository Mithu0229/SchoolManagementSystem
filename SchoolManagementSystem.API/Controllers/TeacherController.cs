using SchoolManagementSystem.API.Helpers;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Teachers.Commands;
using SchoolManagementSystem.Application.School.Teachers.Models;
using SchoolManagementSystem.Application.School.Teachers.Queries;

namespace SchoolManagementSystem.API.Controllers;

public class TeacherController : ProtectedBaseController
{
    [HttpPost("get-teacher-list")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeacherResponse))]
    public async Task<IResult> GetTeacherList([FromBody] PagedRequest request) => await Mediator.Send(new GetTeacherListQuery() { PagedRequest = request });

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeacherResponse))]
    public async Task<IResult> Get(Guid id) => await Mediator.Send(new GetTeacherByIdQuery(id));

    [HttpPost("save-teacher")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeacherResponse))]
    public async Task<IResult> Post([FromBody] TeacherRequest request) => await Mediator.Send(new InsertTeacherCommand() { Teacher = request });

    [HttpPut("update-teacher")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeacherResponse))]
    public async Task<IResult> Put([FromBody] TeacherRequest request) => await Mediator.Send(new UpdateTeacherCommand() { Teacher = request });

    [HttpDelete("delete-teacher/{id}")]
    public async Task<IResult> DeleteTeacher(Guid id) => await Mediator.Send(new DeleteTeacherCommand(id));

    [HttpGet("get-teacher-dropdown")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<DropdownModel>))]
    public async Task<IResult> GetTeacherDropdown() => await Mediator.Send(new GetTeacherDropdownQuery());
}
