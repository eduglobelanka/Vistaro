namespace Vistro.Application.DTOs.Students;

public sealed class AvailableStudentSearchResponseDto
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public IReadOnlyCollection<AvailableStudentSearchResultDto> Items { get; init; } = [];
}
