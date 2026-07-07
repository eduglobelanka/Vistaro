using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.Messages;
using Vistro.Application.Interfaces.Messages;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/job-invitations")]
[Authorize(Roles = $"{UserRole.Student},{UserRole.ShopOwner}")]
public sealed class JobInvitationsController(IMessageService messageService) : ControllerBase
{
    [HttpPost("send")]
    [Authorize(Roles = UserRole.ShopOwner)]
    public async Task<ActionResult<ApiResponse<JobInvitationResponseDto>>> Send(
        SendJobInvitationDto request,
        CancellationToken cancellationToken)
    {
        var response = await messageService.SendJobInvitationAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<JobInvitationResponseDto>.Success(response, "Job invitation sent."));
    }

    [HttpPut("{id:guid}/accept")]
    [Authorize(Roles = UserRole.Student)]
    public async Task<ActionResult<ApiResponse<JobInvitationResponseDto>>> Accept(Guid id, CancellationToken cancellationToken)
    {
        var response = await messageService.AcceptInvitationAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobInvitationResponseDto>.Success(response, "Job invitation accepted."));
    }

    [HttpPut("{id:guid}/decline")]
    [Authorize(Roles = UserRole.Student)]
    public async Task<ActionResult<ApiResponse<JobInvitationResponseDto>>> Decline(Guid id, CancellationToken cancellationToken)
    {
        var response = await messageService.DeclineInvitationAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobInvitationResponseDto>.Success(response, "Job invitation declined."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
