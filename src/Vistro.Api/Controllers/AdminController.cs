using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.Common;
using Vistro.Application.DTOs.Admin;
using Vistro.Application.DTOs.AuditLogs;
using Vistro.Application.DTOs.JobApplications;
using Vistro.Application.Interfaces.Admin;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = UserRole.Admin)]
public sealed class AdminController(IAdminService adminService) : ControllerBase
{
    [HttpGet("dashboard/stats")]
    public async Task<ActionResult<ApiResponse<AdminDashboardStatsDto>>> GetDashboardStats(CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminDashboardStatsDto>.Success(await adminService.GetDashboardStatsAsync(cancellationToken)));
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<AdminPagedResponseDto<AdminUserResponseDto>>>> GetUsers([FromQuery] AdminQueryDto query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminPagedResponseDto<AdminUserResponseDto>>.Success(await adminService.GetUsersAsync(query, cancellationToken)));
    }

    [HttpGet("users/{id}")]
    public async Task<ActionResult<ApiResponse<AdminUserResponseDto>>> GetUser(string id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminUserResponseDto>.Success(await adminService.GetUserAsync(id, cancellationToken)));
    }

    [HttpPut("users/{id}/activate")]
    public async Task<ActionResult<ApiResponse<AdminUserResponseDto>>> ActivateUser(string id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminUserResponseDto>.Success(await adminService.ActivateUserAsync(id, cancellationToken), "User activated."));
    }

    [HttpPut("users/{id}/deactivate")]
    public async Task<ActionResult<ApiResponse<AdminUserResponseDto>>> DeactivateUser(string id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminUserResponseDto>.Success(await adminService.DeactivateUserAsync(id, cancellationToken), "User deactivated."));
    }

    [HttpDelete("users/{id}")]
    public async Task<ActionResult<ApiResponse<AdminUserResponseDto>>> DeleteUser(string id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminUserResponseDto>.Success(await adminService.DeleteUserAsync(id, cancellationToken), "User deleted."));
    }

    [HttpGet("shop-owners")]
    public async Task<ActionResult<ApiResponse<AdminPagedResponseDto<AdminShopOwnerResponseDto>>>> GetShopOwners([FromQuery] AdminQueryDto query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminPagedResponseDto<AdminShopOwnerResponseDto>>.Success(await adminService.GetShopOwnersAsync(query, cancellationToken)));
    }

    [HttpGet("shop-owners/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AdminShopOwnerResponseDto>>> GetShopOwner(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminShopOwnerResponseDto>.Success(await adminService.GetShopOwnerAsync(id, cancellationToken)));
    }

    [HttpPut("shop-owners/{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<AdminShopOwnerResponseDto>>> ApproveShopOwner(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminShopOwnerResponseDto>.Success(await adminService.ApproveShopOwnerAsync(id, cancellationToken), "Shop owner approved."));
    }

    [HttpPut("shop-owners/{id:guid}/reject")]
    public async Task<ActionResult<ApiResponse<AdminShopOwnerResponseDto>>> RejectShopOwner(Guid id, AdminCommentDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminShopOwnerResponseDto>.Success(await adminService.RejectShopOwnerAsync(id, request, cancellationToken), "Shop owner rejected."));
    }

    [HttpGet("business-documents")]
    public async Task<ActionResult<ApiResponse<AdminPagedResponseDto<AdminBusinessDocumentResponseDto>>>> GetBusinessDocuments([FromQuery] AdminQueryDto query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminPagedResponseDto<AdminBusinessDocumentResponseDto>>.Success(await adminService.GetBusinessDocumentsAsync(query, cancellationToken)));
    }

    [HttpPut("business-documents/{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<AdminBusinessDocumentResponseDto>>> ApproveBusinessDocument(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminBusinessDocumentResponseDto>.Success(await adminService.ApproveBusinessDocumentAsync(id, cancellationToken), "Business document approved."));
    }

    [HttpPut("business-documents/{id:guid}/reject")]
    public async Task<ActionResult<ApiResponse<AdminBusinessDocumentResponseDto>>> RejectBusinessDocument(Guid id, AdminCommentDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminBusinessDocumentResponseDto>.Success(await adminService.RejectBusinessDocumentAsync(id, request, cancellationToken), "Business document rejected."));
    }

    [HttpGet("business-documents/{id:guid}/download")]
    public async Task<IActionResult> DownloadBusinessDocument(Guid id, CancellationToken cancellationToken)
    {
        var file = await adminService.DownloadBusinessDocumentAsync(id, cancellationToken);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpGet("job-postings")]
    public async Task<ActionResult<ApiResponse<AdminPagedResponseDto<AdminJobPostingResponseDto>>>> GetJobPostings([FromQuery] AdminQueryDto query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminPagedResponseDto<AdminJobPostingResponseDto>>.Success(await adminService.GetJobPostingsAsync(query, cancellationToken)));
    }

    [HttpPut("job-postings/{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<AdminJobPostingResponseDto>>> ApproveJobPosting(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobPostingResponseDto>.Success(await adminService.ApproveJobPostingAsync(id, cancellationToken), "Job posting approved."));
    }

    [HttpPut("job-postings/{id:guid}/close")]
    public async Task<ActionResult<ApiResponse<AdminJobPostingResponseDto>>> CloseJobPosting(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobPostingResponseDto>.Success(await adminService.CloseJobPostingAsync(id, cancellationToken), "Job posting closed."));
    }

    [HttpPut("job-postings/{id:guid}/deactivate")]
    public async Task<ActionResult<ApiResponse<AdminJobPostingResponseDto>>> DeactivateJobPosting(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobPostingResponseDto>.Success(await adminService.DeactivateJobPostingAsync(id, cancellationToken), "Job posting deactivated."));
    }

    [HttpDelete("job-postings/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AdminJobPostingResponseDto>>> DeleteJobPosting(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobPostingResponseDto>.Success(await adminService.DeleteJobPostingAsync(id, cancellationToken), "Job posting deleted."));
    }

    [HttpGet("job-applications")]
    public async Task<ActionResult<ApiResponse<AdminPagedResponseDto<AdminJobApplicationResponseDto>>>> GetJobApplications([FromQuery] AdminQueryDto query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminPagedResponseDto<AdminJobApplicationResponseDto>>.Success(await adminService.GetJobApplicationsAsync(query, cancellationToken)));
    }

    [HttpGet("applications/pending")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<AdminJobApplicationResponseDto>>>> GetPendingApplications(CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<IReadOnlyCollection<AdminJobApplicationResponseDto>>.Success(await adminService.GetPendingApplicationsAsync(cancellationToken)));
    }

    [HttpPut("applications/{id:guid}/approve-for-employer")]
    public async Task<ActionResult<ApiResponse<AdminJobApplicationResponseDto>>> ApproveApplicationForEmployer(Guid id, AdminApplicationReviewDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobApplicationResponseDto>.Success(await adminService.ApproveApplicationForEmployerAsync(GetCurrentUserId(), id, request, cancellationToken), "Application approved for employer review."));
    }

    [HttpPut("applications/{id:guid}/reject")]
    public async Task<ActionResult<ApiResponse<AdminJobApplicationResponseDto>>> RejectApplication(Guid id, AdminApplicationReviewDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobApplicationResponseDto>.Success(await adminService.RejectApplicationAsync(GetCurrentUserId(), id, request, cancellationToken), "Application rejected."));
    }

    [HttpPut("applications/{id:guid}/request-more-information")]
    public async Task<ActionResult<ApiResponse<AdminJobApplicationResponseDto>>> RequestMoreInformation(Guid id, AdminApplicationReviewDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobApplicationResponseDto>.Success(await adminService.RequestMoreInformationAsync(GetCurrentUserId(), id, request, cancellationToken), "More information requested."));
    }

    [HttpGet("interviews/pending")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<AdminJobApplicationResponseDto>>>> GetInterviewRequests(CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<IReadOnlyCollection<AdminJobApplicationResponseDto>>.Success(await adminService.GetInterviewRequestsAsync(cancellationToken)));
    }

    [HttpPut("interviews/{applicationId:guid}/approve")]
    public async Task<ActionResult<ApiResponse<AdminJobApplicationResponseDto>>> ApproveInterview(Guid applicationId, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminJobApplicationResponseDto>.Success(await adminService.ApproveInterviewAsync(GetCurrentUserId(), applicationId, cancellationToken), "Interview approved."));
    }

    [HttpPost("contact-releases/{jobApplicationId:guid}/approve")]
    public async Task<ActionResult<ApiResponse<ContactReleaseResponseDto>>> ApproveContactRelease(Guid jobApplicationId, AdminContactReleaseDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<ContactReleaseResponseDto>.Success(await adminService.ApproveContactReleaseAsync(GetCurrentUserId(), jobApplicationId, request, cancellationToken), "Contact release approved."));
    }

    [HttpPost("contact-releases/{jobApplicationId:guid}/deny")]
    public async Task<ActionResult<ApiResponse<object>>> DenyContactRelease(Guid jobApplicationId, AdminApplicationReviewDto request, CancellationToken cancellationToken)
    {
        await adminService.DenyContactReleaseAsync(GetCurrentUserId(), jobApplicationId, request, cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Contact release denied."));
    }

    [HttpGet("messages/pending")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<AdminMessageResponseDto>>>> GetPendingMessages(CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<IReadOnlyCollection<AdminMessageResponseDto>>.Success(await adminService.GetPendingMessagesAsync(cancellationToken)));
    }

    [HttpPut("messages/{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<ModeratedMessageResponseDto>>> ApproveMessage(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<ModeratedMessageResponseDto>.Success(await adminService.ApproveMessageAsync(GetCurrentUserId(), id, cancellationToken), "Message approved."));
    }

    [HttpPut("messages/{id:guid}/reject")]
    public async Task<ActionResult<ApiResponse<ModeratedMessageResponseDto>>> RejectMessage(Guid id, AdminModeratedMessageReviewDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<ModeratedMessageResponseDto>.Success(await adminService.RejectMessageAsync(GetCurrentUserId(), id, request, cancellationToken), "Message rejected."));
    }

    [HttpGet("messages")]
    public async Task<ActionResult<ApiResponse<AdminPagedResponseDto<AdminMessageResponseDto>>>> GetMessages([FromQuery] AdminQueryDto query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AdminPagedResponseDto<AdminMessageResponseDto>>.Success(await adminService.GetMessagesAsync(query, cancellationToken)));
    }

    [HttpGet("audit-logs")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<AuditLogResponseDto>>>> GetAuditLogs([FromQuery] int count, CancellationToken cancellationToken)
    {
        var take = count <= 0 ? 20 : count;
        return Ok(ApiResponse<IReadOnlyCollection<AuditLogResponseDto>>.Success(await adminService.GetAuditLogsAsync(take, cancellationToken)));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
