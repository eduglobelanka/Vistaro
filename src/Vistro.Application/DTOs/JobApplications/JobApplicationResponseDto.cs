using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.JobApplications;

public sealed class JobApplicationResponseDto
{
    public Guid Id { get; init; }
    public Guid JobPostingId { get; init; }
    public Guid StudentProfileId { get; init; }
    public string? CoverMessage { get; init; }
    public JobApplicationStatus Status { get; init; }
    public AdminReviewStatus AdminReviewStatus { get; init; }
    public string? AdminComment { get; init; }
    public EmployerApplicationStatus EmployerStatus { get; init; }
    public DateTime AppliedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public DateTime? AdminReviewedAt { get; init; }
    public DateTime? EmployerReviewedAt { get; init; }
    public DateTime? InterviewRequestedAt { get; init; }
    public DateTime? ContactReleasedAt { get; init; }
    public bool IsContactReleased { get; init; }
    public bool IsActive { get; init; }
    public string JobTitle { get; init; } = string.Empty;
    public string JobCategory { get; init; } = string.Empty;
    public string JobCity { get; init; } = string.Empty;
    public string ShopName { get; init; } = string.Empty;
    public string StudentFullName { get; init; } = string.Empty;
    public string CandidateCode { get; init; } = string.Empty;
    public string? StudentEmail { get; init; }
    public string? StudentPhoneNumber { get; init; }
    public string StudentCity { get; init; } = string.Empty;
}
