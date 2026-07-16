using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.JobApplications;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/job-applications")]
[Authorize]
public sealed class JobApplicationsController(IJobApplicationService jobApplicationService) : ControllerBase
{
    [HttpPost("{jobPostingId:guid}/apply")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> Apply(
        Guid jobPostingId,
        ApplyJobApplicationDto request,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.ApplyAsync(
            GetCurrentUserId(),
            jobPostingId,
            request,
            cancellationToken);

        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Job application submitted."));
    }

    [HttpGet("my")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<JobApplicationResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<JobApplicationResponseDto>>>> GetMy(
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.GetMyAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<JobApplicationResponseDto>>.Success(response));
    }

    [HttpGet("employer")]
    [Authorize(Roles = UserRole.ShopOwner)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<JobApplicationResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<JobApplicationResponseDto>>>> GetEmployerApplications(
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.GetEmployerApplicationsAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<JobApplicationResponseDto>>.Success(response));
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = UserRole.ShopOwner)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> UpdateStatus(
        Guid id,
        UpdateJobApplicationStatusDto request,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.UpdateStatusAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Job application status updated."));
    }

    [HttpPut("{id:guid}/request-interview")]
    [Authorize(Roles = UserRole.ShopOwner)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> RequestInterview(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.RequestInterviewAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Interview request submitted for admin coordination."));
    }

    [HttpPut("{id:guid}/conditional-offer")]
    [Authorize(Roles = UserRole.ShopOwner)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> MakeConditionalOffer(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.MakeConditionalOfferAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Conditional offer submitted."));
    }

    [HttpPost("messages")]
    [ProducesResponseType(typeof(ApiResponse<ModeratedMessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ModeratedMessageResponseDto>>> SendModeratedMessage(
        SendModeratedMessageDto request,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.SendModeratedMessageAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<ModeratedMessageResponseDto>.Success(response, "Message submitted for admin moderation."));
    }

    [HttpGet("messages")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<ModeratedMessageResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<ModeratedMessageResponseDto>>>> GetApprovedMessages(
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.GetApprovedMessagesAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<ModeratedMessageResponseDto>>.Success(response));
    }

    [HttpPost("{id:guid}/contact-release/request")]
    [Authorize(Roles = UserRole.ShopOwner)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> RequestContactRelease(
        Guid id,
        RequestContactReleaseDto request,
        CancellationToken cancellationToken)
    {
        await jobApplicationService.RequestContactReleaseAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Contact release request submitted to admin."));
    }

    [HttpPut("{id:guid}/interview/accept")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> AcceptInterview(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.AcceptInterviewAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Interview accepted."));
    }

    [HttpPut("{id:guid}/interview/decline")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> DeclineInterview(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.DeclineInterviewAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Interview declined."));
    }

    [HttpPut("{id:guid}/offer/accept")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> AcceptOffer(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.AcceptOfferAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Offer accepted."));
    }

    [HttpPut("{id:guid}/offer/decline")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> DeclineOffer(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.DeclineOfferAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Offer declined."));
    }

    [HttpPut("{id:guid}/withdraw")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<JobApplicationResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobApplicationResponseDto>>> Withdraw(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobApplicationService.WithdrawAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<JobApplicationResponseDto>.Success(response, "Job application withdrawn."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
