using AutoMapper;
using FluentValidation;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Interfaces.JobPostings;

namespace Vistro.Application.Services.JobPostings;

public sealed class JobSearchService(
    IJobPostingRepository jobPostingRepository,
    IMapper mapper,
    IValidator<JobSearchRequestDto> validator)
    : IJobSearchService
{
    public async Task<JobSearchResponseDto> SearchAsync(
        JobSearchRequestDto request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var (items, totalCount) = await jobPostingRepository.SearchPublishedAsync(request, cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new JobSearchResponseDto
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Items = mapper.Map<IReadOnlyCollection<JobSearchResultDto>>(items)
        };
    }
}
