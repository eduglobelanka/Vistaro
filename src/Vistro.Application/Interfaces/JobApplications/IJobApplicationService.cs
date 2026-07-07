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
}
