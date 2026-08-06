using Vistro.Application.DTOs.Admin;
using Vistro.Application.DTOs.AuditLogs;
using Vistro.Application.DTOs.JobApplications;

namespace Vistro.Application.Interfaces.Admin;

public interface IAdminService
{
    Task<AdminDashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken);
    Task<AdminPagedResponseDto<AdminUserResponseDto>> GetUsersAsync(AdminQueryDto query, CancellationToken cancellationToken);
    Task<AdminUserResponseDto> GetUserAsync(string id, CancellationToken cancellationToken);
    Task<AdminUserResponseDto> ActivateUserAsync(string id, CancellationToken cancellationToken);
    Task<AdminUserResponseDto> DeactivateUserAsync(string id, CancellationToken cancellationToken);
    Task<AdminUserResponseDto> DeleteUserAsync(string id, CancellationToken cancellationToken);
    Task<AdminPagedResponseDto<AdminShopOwnerResponseDto>> GetShopOwnersAsync(AdminQueryDto query, CancellationToken cancellationToken);
    Task<AdminShopOwnerResponseDto> GetShopOwnerAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminShopOwnerResponseDto> ApproveShopOwnerAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminShopOwnerResponseDto> RejectShopOwnerAsync(Guid id, AdminCommentDto request, CancellationToken cancellationToken);
    Task<AdminPagedResponseDto<AdminBusinessDocumentResponseDto>> GetBusinessDocumentsAsync(AdminQueryDto query, CancellationToken cancellationToken);
    Task<AdminBusinessDocumentResponseDto> ApproveBusinessDocumentAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminBusinessDocumentResponseDto> RejectBusinessDocumentAsync(Guid id, AdminCommentDto request, CancellationToken cancellationToken);
    Task<AdminDownloadDocumentResponseDto> DownloadBusinessDocumentAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminPagedResponseDto<AdminJobPostingResponseDto>> GetJobPostingsAsync(AdminQueryDto query, CancellationToken cancellationToken);
    Task<AdminJobPostingResponseDto> ApproveJobPostingAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminJobPostingResponseDto> CloseJobPostingAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminJobPostingResponseDto> DeactivateJobPostingAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminJobPostingResponseDto> DeleteJobPostingAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminPagedResponseDto<AdminJobApplicationResponseDto>> GetJobApplicationsAsync(AdminQueryDto query, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<AdminJobApplicationResponseDto>> GetPendingApplicationsAsync(CancellationToken cancellationToken);
    Task<AdminJobApplicationResponseDto> ApproveApplicationForEmployerAsync(string adminUserId, Guid id, AdminApplicationReviewDto request, CancellationToken cancellationToken);
    Task<AdminJobApplicationResponseDto> RejectApplicationAsync(string adminUserId, Guid id, AdminApplicationReviewDto request, CancellationToken cancellationToken);
    Task<AdminJobApplicationResponseDto> RequestMoreInformationAsync(string adminUserId, Guid id, AdminApplicationReviewDto request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<AdminJobApplicationResponseDto>> GetInterviewRequestsAsync(CancellationToken cancellationToken);
    Task<AdminJobApplicationResponseDto> ApproveInterviewAsync(string adminUserId, Guid id, CancellationToken cancellationToken);
    Task<ContactReleaseResponseDto> ApproveContactReleaseAsync(string adminUserId, Guid jobApplicationId, AdminContactReleaseDto request, CancellationToken cancellationToken);
    Task DenyContactReleaseAsync(string adminUserId, Guid jobApplicationId, AdminApplicationReviewDto request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<AdminMessageResponseDto>> GetPendingMessagesAsync(CancellationToken cancellationToken);
    Task<ModeratedMessageResponseDto> ApproveMessageAsync(string adminUserId, Guid id, CancellationToken cancellationToken);
    Task<ModeratedMessageResponseDto> RejectMessageAsync(string adminUserId, Guid id, AdminModeratedMessageReviewDto request, CancellationToken cancellationToken);
    Task<AdminPagedResponseDto<AdminMessageResponseDto>> GetMessagesAsync(AdminQueryDto query, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<AuditLogResponseDto>> GetAuditLogsAsync(int count, CancellationToken cancellationToken);
}
