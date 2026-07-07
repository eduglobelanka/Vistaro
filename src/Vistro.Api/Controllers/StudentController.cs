using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.Students;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/student")]
public sealed class StudentController(IStudentProfileService studentProfileService) : ControllerBase
{
    [HttpPost("profile")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<StudentProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StudentProfileResponseDto>>> CreateProfile(
        RegisterStudentDto request,
        CancellationToken cancellationToken)
    {
        var response = await studentProfileService.CreateProfileAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<StudentProfileResponseDto>.Success(response, "Student profile created."));
    }

    [HttpGet("profile")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<StudentProfileResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StudentProfileResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentProfileResponseDto>>> GetProfile(CancellationToken cancellationToken)
    {
        var response = await studentProfileService.GetProfileForStudentAsync(GetCurrentUserId(), cancellationToken);
        return response is null
            ? NotFound(ApiResponse<StudentProfileResponseDto>.Failure("Student profile was not found."))
            : Ok(ApiResponse<StudentProfileResponseDto>.Success(response));
    }

    [HttpGet("profile/{profileId:guid}")]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<StudentProfileResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StudentProfileResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentProfileResponseDto>>> GetProfileForAdmin(
        Guid profileId,
        CancellationToken cancellationToken)
    {
        var response = await studentProfileService.GetProfileByIdForAdminAsync(profileId, cancellationToken);
        return response is null
            ? NotFound(ApiResponse<StudentProfileResponseDto>.Failure("Student profile was not found."))
            : Ok(ApiResponse<StudentProfileResponseDto>.Success(response));
    }

    [HttpPut("profile")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<StudentProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StudentProfileResponseDto>>> UpdateProfile(
        UpdateStudentProfileDto request,
        CancellationToken cancellationToken)
    {
        var response = await studentProfileService.UpdateProfileAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<StudentProfileResponseDto>.Success(response, "Student profile updated."));
    }

    [HttpDelete("profile")]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProfile(CancellationToken cancellationToken)
    {
        await studentProfileService.DeleteProfileAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Student profile deleted."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
