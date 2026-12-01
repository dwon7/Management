using System.Security.Claims;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.StudyPath;
using HongHaDSS.API.Services.StudyPath;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

/// <summary>API đề xuất lộ trình học (Study Path Engine) - phần thứ hai của DSS.</summary>
[ApiController]
[Route("api/study-path")]
[Authorize]
public class StudyPathController : ControllerBase
{
    private readonly IStudyPathService _service;
    public StudyPathController(IStudyPathService service) => _service = service;

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost("generate")]
    public async Task<IActionResult> Generate(GenerateStudyPathRequestDto dto) => Ok(await _service.GenerateAsync(dto));

    [HttpGet("student/{studentId}/pending")]
    public async Task<IActionResult> GetPending(int studentId) => Ok(await _service.GetPendingAsync(studentId));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateRecommendationStatusDto dto)
    {
        var reviewerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _service.UpdateStatusAsync(id, dto.Status, reviewerId) ? NoContent() : NotFound();
    }
}
