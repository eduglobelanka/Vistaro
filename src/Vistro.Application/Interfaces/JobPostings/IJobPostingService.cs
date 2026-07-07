using Vistro.Application.DTOs.JobPostings;

namespace Vistro.Application.Interfaces.JobPostings;

public interface IJobPostingService
{
    Task<JobPostingResponseDto> CreateAsync(string userId, CreateJobPostingDto request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobPostingResponseDto>> GetMyAsync(string userId, CancellationToken cancellationToken);
    Task<JobPostingResponseDto?> GetByIdAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<JobPostingResponseDto> UpdateAsync(string userId, Guid id, UpdateJobPostingDto request, CancellationToken cancellationToken);
    Task DeleteAsync(string userId, Guid id, CancellationToken cancellationToken);
}
