using Microsoft.AspNetCore.Authorization;
using SchoolManagementSystem.API.Authorization;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Students.Commands;
using SchoolManagementSystem.Application.School.Students.Models;
using SchoolManagementSystem.Application.School.Students.Queries;

namespace SchoolManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize, StaffOnly]
    public class StudentInfoController : PublicBaseController
    {
        private readonly IWebHostEnvironment _env;
        public StudentInfoController(IWebHostEnvironment env)
        {
            _env = env;
        }
        [HttpPost("save-student")]
        [AllowAnonymous] // online registration from the login page
        [RequestSizeLimit(5 * 1024 * 1024)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentInfoResponse))]
        public async Task<IResult> Post([FromForm] StudentInfoRequest request)
        {
            string? imagePath = null;

            if (request.Image != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(request.Image.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                    return Result.Fail<string>(StatusCodes.Status400BadRequest, "Only .jpg, .jpeg or .png images are allowed.");
                var uploadFolder = Path.Combine(_env.WebRootPath, "uploads/students");
                Directory.CreateDirectory(uploadFolder);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, fileName);

                // ✅ Save image
                using var stream = new FileStream(filePath, FileMode.Create);
                await request.Image.CopyToAsync(stream);

                imagePath = $"/uploads/students/{fileName}";
                request.ImagePath = imagePath;
            }
            InsertStudentInfoCommand cmd = new InsertStudentInfoCommand() { StudentInfo = request };

            return await Mediator.Send(cmd);
        }

        [HttpGet("{id}")]
        [StudentSelf("id")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentInfoResponse))]
        public Task<IResult> Get(Guid id)
        {
            return Mediator.Send(new GetStudentInfoByIdQuery(id));
        }


        [HttpPost(("get-student-list"))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentInfoResponse))]
        public async Task<IResult> GetStudentList([FromBody] PagedRequest request)
        {
            return await Mediator.Send(new GetStudentListQuery() { PagedRequest = request });//
        }

        [HttpPost("get-student-user-list")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResult<StudentUserResponse>))]
        public async Task<IResult> GetStudentUserList([FromBody] PagedRequest request)
        {
            return await Mediator.Send(new GetStudentUserListQuery() { PagedRequest = request });
        }

        [HttpPut("update-student-user")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        public async Task<IResult> UpdateStudentUser([FromBody] UpdateStudentUserRequest request)
        {
            return await Mediator.Send(new UpdateStudentUserCommand() { Request = request });
        }

        [HttpPut("update-student")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentInfoResponse))]
        public async Task<IResult> Put([FromForm] StudentInfoRequest request)
        {
            string? imagePath = null;

            if (request.Image != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(request.Image.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                    return Result.Fail<string>(StatusCodes.Status400BadRequest, "Only .jpg, .jpeg or .png images are allowed.");
                var uploadFolder = Path.Combine(_env.WebRootPath, "uploads/students");
                Directory.CreateDirectory(uploadFolder);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, fileName);

                // ✅ Save image
                using var stream = new FileStream(filePath, FileMode.Create);
                await request.Image.CopyToAsync(stream);

                imagePath = $"/uploads/students/{fileName}";
                request.ImagePath = imagePath;
            }

            UpdateStudentInfoCommand cmd = new UpdateStudentInfoCommand() { StudentInfo = request };
            return await Mediator.Send(cmd);
        }

        [HttpPut("update-student-info")]
        [StudentSelf("request")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentInfoResponse))]
        public async Task<IResult> UpdateStudentInfoOnly([FromForm] StudentInfoUpdateRequest request)
        {
            string? imagePath = null;

            if (request.Image != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(request.Image.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                    return Result.Fail<string>(StatusCodes.Status400BadRequest, "Only .jpg, .jpeg or .png images are allowed.");
                var uploadFolder = Path.Combine(_env.WebRootPath, "uploads/students");
                Directory.CreateDirectory(uploadFolder);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await request.Image.CopyToAsync(stream);

                imagePath = $"/uploads/students/{fileName}";
                request.ImagePath = imagePath;
            }

            UpdateStudentInfoOnlyCommand cmd = new UpdateStudentInfoOnlyCommand() { StudentInfo = request };
            return await Mediator.Send(cmd);
        }

        [HttpPut("update-student-photo/{id}")]
        [StudentSelf("id")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(5 * 1024 * 1024)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
        public async Task<IResult> UpdateStudentPhoto(Guid id, IFormFile image)
        {
            if (image == null || image.Length == 0)
                return Result.Fail<string>(StatusCodes.Status400BadRequest, "Please select an image.");

            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                return Result.Fail<string>(StatusCodes.Status400BadRequest, "Only .jpg, .jpeg or .png images are allowed.");

            var uploadFolder = Path.Combine(_env.WebRootPath, "uploads/students");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            using (var stream = new FileStream(Path.Combine(uploadFolder, fileName), FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return await Mediator.Send(new UpdateStudentPhotoCommand
            {
                StudentId = id,
                ImagePath = $"/uploads/students/{fileName}"
            });
        }

        [HttpDelete("delete-student/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
        public async Task<IResult> Delete(Guid id)
        {
            return await Mediator.Send(new DeleteStudentInfoCommand(id));
        }

        [HttpGet("get-student-dropdown")]
        public async Task<IResult> GetStudentDropdown() => await Mediator.Send(new GetStudentDropdownQuery());

        [HttpGet("get-student-application-pdf/{studentId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileContentResult))]
        public async Task<IActionResult> GetStudentApplicationPdf(Guid studentId)
        {
            var result = await Mediator.Send(new GetStudentApplicationPdfQuery(studentId));
            if (result.IsSuccess && result is IResult<StudentApplicationPdfResponse> pdfResult && pdfResult.Data != null)
            {
                return File(pdfResult.Data.Content, pdfResult.Data.ContentType);
            }
            return NotFound(result);
        }

        /// <summary>
        /// Downloads the sample Excel containing exactly the fields required by save-student.
        /// </summary>
        [HttpGet("download-student-sample-excel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileContentResult))]
        public async Task<IActionResult> DownloadStudentSampleExcel()
        {
            var result = await Mediator.Send(new GetStudentSampleExcelQuery());
            if (result.IsSuccess && result is IResult<StudentExcelFileResponse> fileResult && fileResult.Data != null)
            {
                return File(fileResult.Data.Content, fileResult.Data.ContentType, fileResult.Data.FileName);
            }
            return StatusCode(StatusCodes.Status500InternalServerError, result);
        }

        /// <summary>
        /// Downloads the student list Excel populated with filtered or all students, formatted as the sample template.
        /// </summary>
        [HttpPost("download-student-list-excel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileContentResult))]
        public async Task<IActionResult> DownloadStudentListExcel([FromBody] ExportStudentListExcelQuery query)
        {
            var result = await Mediator.Send(query ?? new ExportStudentListExcelQuery());
            if (result.IsSuccess && result is IResult<StudentExcelFileResponse> fileResult && fileResult.Data != null)
            {
                return File(fileResult.Data.Content, fileResult.Data.ContentType, fileResult.Data.FileName);
            }
            return StatusCode(StatusCodes.Status500InternalServerError, result);
        }

        /// <summary>
        /// Uploads a student Excel. Every row is validated first; if all rows are valid each one is
        /// saved through the same InsertStudentInfoCommand used by save-student.
        /// </summary>
        [HttpPost("upload-student-excel")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentExcelImportResponse))]
        public async Task<IResult> UploadStudentExcel([FromForm] StudentExcelUploadRequest request)
        {
            return await Mediator.Send(new ImportStudentExcelCommand { File = request.File });
        }
    }
}

