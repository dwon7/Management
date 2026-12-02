using HongHaDSS.API.DTOs.Mobile;
using HongHaDSS.API.Services.Mobile;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers.Mobile;

/// <summary>Endpoint #1 cho app mobile EduForecast — docs/api-contracts.md.</summary>
[ApiController]
[Route("api/mobile/auth")]
public class MobileAuthController : ControllerBase
{
    private readonly IMobileAppService _service;
    public MobileAuthController(IMobileAppService service) => _service = service;

    [HttpPost("login")]
    public async Task<IActionResult> Login(MobileLoginRequest dto) =>
        Ok(await _service.LoginAsync(dto.Username, dto.Password));
}
