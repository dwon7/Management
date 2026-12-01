using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.AdminOrAdvisor)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;
    public ReportsController(IReportService service) => _service = service;

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard() => Ok(await _service.GetDashboardAsync());
}
