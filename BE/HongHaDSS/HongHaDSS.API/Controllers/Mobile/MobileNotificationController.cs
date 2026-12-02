using HongHaDSS.API.DTOs.Mobile;
using HongHaDSS.API.Services.Mobile;
using Microsoft.AspNetCore.Mvc;

namespace HongHaDSS.API.Controllers.Mobile;

/// <summary>docs/api-contracts.md endpoint #17-19 (A4 + Inbox thông báo).</summary>
[ApiController]
[Route("api/mobile")]
public class MobileNotificationController : ControllerBase
{
    private readonly IMobileAppService _service;
    public MobileNotificationController(IMobileAppService service) => _service = service;

    [HttpPost("notifications/send")]
    public async Task<IActionResult> SendBulk(MobileSendBulkNotificationRequest dto) =>
        Ok(await _service.SendBulkNotificationAsync(dto));

    [HttpGet("users/{userId}/notifications")]
    public async Task<IActionResult> GetByUser(string userId) => Ok(await _service.GetNotificationsAsync(userId));

    [HttpPut("notifications/{notificationId}/read")]
    public async Task<IActionResult> MarkRead(string notificationId)
    {
        await _service.MarkNotificationReadAsync(notificationId);
        return NoContent();
    }
}
