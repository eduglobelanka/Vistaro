using Vistro.Application.DTOs.JobPostings;

namespace Vistro.Application.Interfaces.JobPostings;

public interface IJobSearchService
{
    Task<JobSearchResponseDto> SearchAsync(JobSearchRequestDto request, CancellationToken cancellationToken);
}
