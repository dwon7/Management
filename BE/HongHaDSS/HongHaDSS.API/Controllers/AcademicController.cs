using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.Services.Academic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

[ApiController]
[Route("api/faculties")]
[Authorize]
public class FacultiesController : ControllerBase
{
    private readonly IFacultyService _service;
    public FacultiesController(IFacultyService service) => _service = service;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(FacultyDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, FacultyDto dto) => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/majors")]
[Authorize]
public class MajorsController : ControllerBase
{
    private readonly IMajorService _service;
    public MajorsController(IMajorService service) => _service = service;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id)
    {
        var m = await _service.GetByIdAsync(id);
        return m == null ? NotFound() : Ok(m);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(MajorDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, MajorDto dto) => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/classrooms")]
[Authorize]
public class ClassRoomsController : ControllerBase
{
    private readonly IClassRoomService _service;
    public ClassRoomsController(IClassRoomService service) => _service = service;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(ClassRoomDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, ClassRoomDto dto) => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/courses")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _service;
    public CoursesController(ICourseService service) => _service = service;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id)
    {
        var c = await _service.GetByIdAsync(id);
        return c == null ? NotFound() : Ok(c);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(CourseCreateDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, CourseCreateDto dto) => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/curriculum")]
[Authorize]
public class CurriculumController : ControllerBase
{
    private readonly ICurriculumService _service;
    public CurriculumController(ICurriculumService service) => _service = service;

    [HttpGet("by-major/{majorId}")] public async Task<IActionResult> GetByMajor(int majorId) => Ok(await _service.GetByMajorAsync(majorId));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(CurriculumItemCreateDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/semesters")]
[Authorize]
public class SemestersController : ControllerBase
{
    private readonly ISemesterService _service;
    public SemestersController(ISemesterService service) => _service = service;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(SemesterDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, SemesterDto dto) => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/course-offerings")]
[Authorize]
public class CourseOfferingsController : ControllerBase
{
    private readonly ICourseOfferingService _service;
    public CourseOfferingsController(ICourseOfferingService service) => _service = service;

    [HttpGet("by-semester/{semesterId}")] public async Task<IActionResult> GetBySemester(int semesterId) => Ok(await _service.GetBySemesterAsync(semesterId));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost] public async Task<IActionResult> Create([FromBody] CreateOfferingRequest req)
        => Ok(await _service.CreateAsync(req.CourseId, req.SemesterId, req.LecturerName, req.MaxStudents));
}

public class CreateOfferingRequest
{
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public string? LecturerName { get; set; }
    public int MaxStudents { get; set; } = 80;
}
