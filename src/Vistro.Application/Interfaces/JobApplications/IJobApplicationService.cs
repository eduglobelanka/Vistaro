using Vistro.Application.DTOs.JobApplications;

namespace Vistro.Application.Interfaces.JobApplications;

public interface IJobApplicationService
{
    Task<JobApplicationResponseDto> ApplyAsync(
        string userId,
        Guid jobPostingId,
        ApplyJobApplicationDto request,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<JobApplicationResponseDto>> GetMyAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<JobApplicationResponseDto>> GetEmployerApplicationsAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<JobApplicationResponseDto> UpdateStatusAsync(
        string userId,
        Guid id,
        UpdateJobApplicationStatusDto request,
        CancellationToken cancellationToken);

    Task<JobApplicationResponseDto> WithdrawAsync(
        string userId,
        Guid id,
        CancellationToken cancellationToken);

    Task<JobApplicationResponseDto> RequestInterviewAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<JobApplicationResponseDto> MakeConditionalOfferAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<JobApplicationResponseDto> AcceptOfferAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<JobApplicationResponseDto> DeclineOfferAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<JobApplicationResponseDto> AcceptInterviewAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<JobApplicationResponseDto> DeclineInterviewAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<ModeratedMessageResponseDto> SendModeratedMessageAsync(string userId, SendModeratedMessageDto request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ModeratedMessageResponseDto>> GetApprovedMessagesAsync(string userId, CancellationToken cancellationToken);
    Task RequestContactReleaseAsync(string userId, Guid id, RequestContactReleaseDto request, CancellationToken cancellationToken);
}
