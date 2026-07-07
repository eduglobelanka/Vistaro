using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.Messages;
using Vistro.Application.Interfaces.Messages;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/messages")]
[Authorize(Roles = $"{UserRole.Student},{UserRole.ShopOwner}")]
public sealed class MessagesController(IMessageService messageService) : ControllerBase
{
    [HttpPost("send")]
    [ProducesResponseType(typeof(ApiResponse<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MessageResponseDto>>> Send(
        SendMessageDto request,
        CancellationToken cancellationToken)
    {
        var response = await messageService.SendAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<MessageResponseDto>.Success(response, "Message sent."));
    }

    [HttpGet("inbox")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<MessageResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<MessageResponseDto>>>> Inbox(
        CancellationToken cancellationToken)
    {
        var response = await messageService.GetInboxAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<MessageResponseDto>>.Success(response));
    }

    [HttpGet("conversation/{conversationId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<MessageResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<MessageResponseDto>>>> Conversation(
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        var response = await messageService.GetConversationByIdAsync(GetCurrentUserId(), conversationId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<MessageResponseDto>>.Success(response));
    }

    [HttpGet("conversation/by-user/{userId}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<MessageResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<MessageResponseDto>>>> ConversationByUser(
        string userId,
        CancellationToken cancellationToken)
    {
        var response = await messageService.GetConversationAsync(GetCurrentUserId(), userId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<MessageResponseDto>>.Success(response));
    }

    [HttpPut("{id:guid}/read")]
    [ProducesResponseType(typeof(ApiResponse<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MessageResponseDto>>> MarkRead(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await messageService.MarkReadAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<MessageResponseDto>.Success(response, "Message marked as read."));
    }

    [HttpPut("read/{messageId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MessageResponseDto>>> MarkReadByRoute(
        Guid messageId,
        CancellationToken cancellationToken)
    {
        var response = await messageService.MarkReadByRouteAsync(GetCurrentUserId(), messageId, cancellationToken);
        return Ok(ApiResponse<MessageResponseDto>.Success(response, "Message marked as read."));
    }

    [HttpPut("{id:guid}/invitation-status")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MessageResponseDto>>> UpdateInvitationStatus(
        Guid id,
        UpdateInvitationStatusDto request,
        CancellationToken cancellationToken)
    {
        var response = await messageService.UpdateInvitationStatusAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<MessageResponseDto>.Success(response, "Invitation status updated."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
