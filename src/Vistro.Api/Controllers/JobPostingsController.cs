using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/job-postings")]
[Authorize(Roles = UserRole.ShopOwner)]
public sealed class JobPostingsController(IJobPostingService jobPostingService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<JobPostingResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobPostingResponseDto>>> Create(
        CreateJobPostingDto request,
        CancellationToken cancellationToken)
    {
        var response = await jobPostingService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<JobPostingResponseDto>.Success(response, "Job posting created."));
    }

    [HttpGet("my")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<JobPostingResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<JobPostingResponseDto>>>> GetMy(
        CancellationToken cancellationToken)
    {
        var response = await jobPostingService.GetMyAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<JobPostingResponseDto>>.Success(response));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<JobPostingResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<JobPostingResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<JobPostingResponseDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await jobPostingService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return response is null
            ? NotFound(ApiResponse<JobPostingResponseDto>.Failure("Job posting was not found."))
            : Ok(ApiResponse<JobPostingResponseDto>.Success(response));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<JobPostingResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobPostingResponseDto>>> Update(
        Guid id,
        UpdateJobPostingDto request,
        CancellationToken cancellationToken)
    {
        var response = await jobPostingService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<JobPostingResponseDto>.Success(response, "Job posting updated."));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await jobPostingService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Job posting deleted."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
