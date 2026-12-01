using System.Security.Claims;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Advising;
using HongHaDSS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

[ApiController]
[Route("api/advising")]
[Authorize]
public class AdvisingController : ControllerBase
{
    private readonly IAdvisingService _service;
    public AdvisingController(IAdvisingService service) => _service = service;

    [Authorize(Roles = Roles.Advisor)]
    [HttpPost]
    public async Task<IActionResult> Create(AdvisingSessionCreateDto dto)
    {
        var advisorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _service.CreateAsync(dto, advisorId));
    }

    [Authorize(Roles = Roles.Advisor)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, AdvisingSessionUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpGet("by-student/{studentId}")]
    public async Task<IActionResult> GetByStudent(int studentId) => Ok(await _service.GetByStudentAsync(studentId));

    [Authorize(Roles = Roles.Advisor)]
    [HttpGet("by-advisor/{advisorUserId}")]
    public async Task<IActionResult> GetByAdvisor(int advisorUserId) => Ok(await _service.GetByAdvisorAsync(advisorUserId));
}
