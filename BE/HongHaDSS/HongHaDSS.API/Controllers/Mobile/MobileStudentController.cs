using HongHaDSS.API.DTOs.Mobile;
using HongHaDSS.API.Services.Mobile;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers.Mobile;

/// <summary>Các endpoint phía Sinh viên (S1-S4) — docs/api-contracts.md endpoint #2-8, #15.</summary>
[ApiController]
[Route("api/mobile")]
public class MobileStudentController : ControllerBase
{
    private readonly IMobileAppService _service;
    public MobileStudentController(IMobileAppService service) => _service = service;

    [HttpGet("students/{studentId}/summary")]
    public async Task<IActionResult> GetSummary(string studentId) => Ok(await _service.GetStudentSummaryAsync(studentId));

    [HttpGet("students/{studentId}/current-courses")]
    public async Task<IActionResult> GetCurrentCourses(string studentId) => Ok(await _service.GetCurrentCoursesAsync(studentId));

    [HttpGet("students/{studentId}/roadmap")]
    public async Task<IActionResult> GetRoadmap(string studentId) => Ok(await _service.GetRecommendedCoursesAsync(studentId));

    [HttpGet("students/{studentId}/prerequisite-tree")]
    public async Task<IActionResult> GetPrerequisiteTree(string studentId) => Ok(await _service.GetPrerequisiteTreeAsync(studentId));

    [HttpGet("students/{studentId}/transcript")]
    public async Task<IActionResult> GetTranscript(string studentId) => Ok(await _service.GetTranscriptHistoryAsync(studentId));

    [HttpGet("students/{studentId}/detail")]
    public async Task<IActionResult> GetDetail(string studentId) => Ok(await _service.GetStudentDetailAsync(studentId));

    [HttpGet("students/{studentId}/risk-factors")]
    public async Task<IActionResult> GetRiskFactors(string studentId) => Ok(await _service.GetRiskFactorsAsync(studentId));

    [HttpGet("students/{studentId}/roadmap-submission")]
    public async Task<IActionResult> GetMySubmission(string studentId)
    {
        var result = await _service.GetMySubmissionAsync(studentId);
        return result == null ? NoContent() : Ok(result);
    }

    [HttpPost("roadmap/{studentId}/submit")]
    public async Task<IActionResult> SubmitRoadmap(string studentId, MobileSubmitRoadmapRequest dto) =>
        Ok(await _service.SubmitRoadmapAsync(studentId, dto.CourseIds));

    [HttpPost("appointments")]
    public async Task<IActionResult> CreateAppointment(MobileCreateAppointmentRequest dto) =>
        Ok(await _service.CreateAppointmentAsync(dto.StudentId, dto.Date, dto.Slot, dto.Note));
}
