namespace Vistro.Application.DTOs.Admin;

public sealed class AdminQueryDto
{
    public string? Search { get; init; }
    public string? Status { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
