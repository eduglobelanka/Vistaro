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
