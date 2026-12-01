using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.Services.Academic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

[ApiController]
[Route("api/enrollments")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _service;
    public EnrollmentsController(IEnrollmentService service) => _service = service;

    [HttpGet("by-student/{studentId}")] public async Task<IActionResult> GetByStudent(int studentId) => Ok(await _service.GetByStudentAsync(studentId));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost] public async Task<IActionResult> Enroll(EnrollmentCreateDto dto) => Ok(await _service.EnrollAsync(dto));
}

[ApiController]
[Route("api/grades")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IEnrollmentService _service;
    public GradesController(IEnrollmentService service) => _service = service;

    [HttpGet("by-student/{studentId}")] public async Task<IActionResult> GetByStudent(int studentId) => Ok(await _service.GetGradesByStudentAsync(studentId));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost] public async Task<IActionResult> Upsert(GradeUpsertDto dto) => Ok(await _service.UpsertGradeAsync(dto));
}

[ApiController]
[Route("api/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _service;
    public AttendanceController(IAttendanceService service) => _service = service;

    [HttpGet("by-student/{studentId}")] public async Task<IActionResult> GetByStudent(int studentId) => Ok(await _service.GetByStudentAsync(studentId));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost] public async Task<IActionResult> Record(AttendanceCreateDto dto) => Ok(await _service.RecordAsync(dto));
}

[ApiController]
[Route("api/tuition")]
[Authorize]
public class TuitionController : ControllerBase
{
    private readonly ITuitionService _service;
    public TuitionController(ITuitionService service) => _service = service;

    [HttpGet("by-student/{studentId}")] public async Task<IActionResult> GetByStudent(int studentId) => Ok(await _service.GetByStudentAsync(studentId));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(TuitionCreateDto dto) => Ok(await _service.CreateAsync(dto));
}

[ApiController]
[Route("api/disciplinary")]
[Authorize]
public class DisciplinaryController : ControllerBase
{
    private readonly IDisciplinaryService _service;
    public DisciplinaryController(IDisciplinaryService service) => _service = service;

    [HttpGet("by-student/{studentId}")] public async Task<IActionResult> GetByStudent(int studentId) => Ok(await _service.GetByStudentAsync(studentId));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost] public async Task<IActionResult> Create(DisciplinaryCreateDto dto) => Ok(await _service.CreateAsync(dto));
}
