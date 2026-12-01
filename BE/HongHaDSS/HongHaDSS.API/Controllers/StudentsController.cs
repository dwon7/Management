using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Student;
using HongHaDSS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Search(string? keyword, int? majorId, string? status, int page = 1, int pageSize = 20)
        => Ok(await _service.SearchAsync(keyword, majorId, status, page, pageSize));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var result = await _service.GetDetailAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost]
    public async Task<IActionResult> Create(StudentCreateDto dto) => Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, StudentUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
