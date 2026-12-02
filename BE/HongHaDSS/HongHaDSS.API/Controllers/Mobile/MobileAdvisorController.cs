using HongHaDSS.API.DTOs.Mobile;
using HongHaDSS.API.Services.Mobile;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers.Mobile;

/// <summary>Các endpoint phía Cố vấn học tập (A1-A3, A5) — docs/api-contracts.md endpoint #9-13, #16, #20-21.</summary>
[ApiController]
[Route("api/mobile")]
public class MobileAdvisorController : ControllerBase
{
    private readonly IMobileAppService _service;
    public MobileAdvisorController(IMobileAppService service) => _service = service;

    [HttpGet("classes/{classId}/students")]
    public async Task<IActionResult> GetStudentsByClass(string classId) => Ok(await _service.GetStudentsByClassAsync(classId));

    [HttpGet("advisor/{advisorId}/submissions")]
    public async Task<IActionResult> GetPendingSubmissions(string advisorId) => Ok(await _service.GetPendingSubmissionsAsync(advisorId));

    [HttpPost("roadmap/submissions/{submissionId}/approve")]
    public async Task<IActionResult> Approve(string submissionId)
    {
        await _service.ApproveSubmissionAsync(submissionId);
        return NoContent();
    }

    [HttpPost("roadmap/submissions/{submissionId}/reject")]
    public async Task<IActionResult> Reject(string submissionId, MobileRejectRequest dto)
    {
        await _service.RejectSubmissionAsync(submissionId, dto.Note);
        return NoContent();
    }

    [HttpGet("advisor/{advisorId}/appointments")]
    public async Task<IActionResult> GetAppointments(string advisorId) => Ok(await _service.GetPendingAppointmentsAsync(advisorId));

    [HttpGet("advisor/{advisorId}/roadmap-aggregate")]
    public async Task<IActionResult> GetRoadmapAggregate(string advisorId) => Ok(await _service.GetRoadmapAggregateAsync(advisorId));

    [HttpPost("advisor/{advisorId}/roadmap-aggregate/submit")]
    public async Task<IActionResult> SubmitRoadmapAggregate(string advisorId, MobileSubmitAggregateRequest dto) =>
        Ok(await _service.SubmitRoadmapAggregateAsync(advisorId, dto));
}
