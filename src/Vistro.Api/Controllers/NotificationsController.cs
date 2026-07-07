using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.Notifications;
using Vistro.Application.Interfaces.Notifications;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public sealed class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<NotificationResponseDto>>>> GetMine(CancellationToken cancellationToken)
    {
        var response = await notificationService.GetMyAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<NotificationResponseDto>>.Success(response));
    }

    [HttpPut("{id:guid}/read")]
    public async Task<ActionResult<ApiResponse<NotificationResponseDto>>> MarkRead(Guid id, CancellationToken cancellationToken)
    {
        var response = await notificationService.MarkReadAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<NotificationResponseDto>.Success(response, "Notification marked as read."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
