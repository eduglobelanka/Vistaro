using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.Students;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/employer/students")]
[Authorize(Roles = UserRole.ShopOwner)]
public sealed class EmployerStudentsController(IAvailableStudentSearchService availableStudentSearchService) : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<AvailableStudentSearchResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AvailableStudentSearchResponseDto>>> Search(
        [FromQuery] AvailableStudentSearchRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await availableStudentSearchService.SearchAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<AvailableStudentSearchResponseDto>.Success(response));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
