using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Admin;

public sealed class AdminJobApplicationResponseDto
{
    public Guid Id { get; init; }
    public Guid JobPostingId { get; init; }
    public string JobTitle { get; init; } = string.Empty;
    public Guid StudentProfileId { get; init; }
    public string StudentFullName { get; init; } = string.Empty;
    public string ShopName { get; init; } = string.Empty;
    public JobApplicationStatus Status { get; init; }
    public AdminReviewStatus AdminReviewStatus { get; init; }
    public string? AdminComment { get; init; }
    public EmployerApplicationStatus EmployerStatus { get; init; }
    public DateTime? AdminReviewedAt { get; init; }
    public DateTime? EmployerReviewedAt { get; init; }
    public DateTime? InterviewRequestedAt { get; init; }
    public DateTime? ContactReleasedAt { get; init; }
    public DateTime AppliedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public bool IsActive { get; init; }
}
