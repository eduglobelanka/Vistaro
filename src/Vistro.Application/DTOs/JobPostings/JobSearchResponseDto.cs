namespace Vistro.Application.DTOs.JobPostings;

public sealed class JobSearchResponseDto
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public IReadOnlyCollection<JobSearchResultDto> Items { get; init; } = [];
}
