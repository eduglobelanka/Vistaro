using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.JobApplications;

public sealed class JobApplicationResponseDto
{
    public Guid Id { get; init; }
    public Guid JobPostingId { get; init; }
    public Guid StudentProfileId { get; init; }
    public string? CoverMessage { get; init; }
    public JobApplicationStatus Status { get; init; }
    public DateTime AppliedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public bool IsActive { get; init; }
    public string JobTitle { get; init; } = string.Empty;
    public string JobCategory { get; init; } = string.Empty;
    public string JobCity { get; init; } = string.Empty;
    public string ShopName { get; init; } = string.Empty;
    public string StudentFullName { get; init; } = string.Empty;
    public string StudentEmail { get; init; } = string.Empty;
    public string StudentCity { get; init; } = string.Empty;
}
