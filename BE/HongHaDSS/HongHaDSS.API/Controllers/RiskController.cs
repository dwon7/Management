using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Risk;
using HongHaDSS.API.Services.Risk;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

/// <summary>API chính của DSS: chạy mô hình và tra cứu kết quả đánh giá nguy cơ học tập.</summary>
[ApiController]
[Route("api/risk")]
[Authorize]
public class RiskController : ControllerBase
{
    private readonly IRiskAssessmentService _service;
    public RiskController(IRiskAssessmentService service) => _service = service;

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpPost("run")]
    public async Task<IActionResult> Run(RunRiskAssessmentRequestDto dto)
        => Ok(await _service.RunAsync(dto.StudentId, dto.SemesterId, manual: true));

    [HttpGet("student/{studentId}/latest")]
    public async Task<IActionResult> GetLatest(int studentId)
    {
        var result = await _service.GetLatestAsync(studentId);
        return result == null ? NotFound() : Ok(result);
    }

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpGet("semester/{semesterId}")]
    public async Task<IActionResult> GetBySemester(int semesterId) => Ok(await _service.GetBySemesterAsync(semesterId));

    [Authorize(Roles = Roles.AdminOrAdvisor)]
    [HttpGet("distribution")]
    public async Task<IActionResult> GetDistribution(int? semesterId) => Ok(await _service.GetDistributionAsync(semesterId));
}

/// <summary>Cấu hình "model base" của DSS: trọng số nhân tố và ngưỡng phân loại mức nguy cơ.</summary>
[ApiController]
[Route("api/risk-config")]
[Authorize(Roles = Roles.Admin)]
public class RiskConfigController : ControllerBase
{
    private readonly IRiskConfigService _service;
    public RiskConfigController(IRiskConfigService service) => _service = service;

    [HttpGet("factors")] public async Task<IActionResult> GetFactors() => Ok(await _service.GetFactorsAsync());

    [HttpPut("factors/{id}")]
    public async Task<IActionResult> UpdateFactor(int id, RiskFactorConfigUpdateDto dto)
        => await _service.UpdateFactorAsync(id, dto) ? NoContent() : NotFound();

    [HttpGet("thresholds")] public async Task<IActionResult> GetThresholds() => Ok(await _service.GetThresholdsAsync());

    [HttpPut("thresholds/{id}")]
    public async Task<IActionResult> UpdateThreshold(int id, RiskLevelThresholdUpdateDto dto)
        => await _service.UpdateThresholdAsync(id, dto) ? NoContent() : NotFound();
}
