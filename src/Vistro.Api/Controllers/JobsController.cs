using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/jobs")]
[Authorize(Roles = UserRole.Student)]
public sealed class JobsController(IJobSearchService jobSearchService) : ControllerBase
{
    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<JobSearchResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<JobSearchResponseDto>>> Search(
        [FromQuery] JobSearchRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await jobSearchService.SearchAsync(request, cancellationToken);
        return Ok(ApiResponse<JobSearchResponseDto>.Success(response));
    }
}
