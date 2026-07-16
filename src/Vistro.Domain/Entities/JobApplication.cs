using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class JobApplication
{
    public Guid Id { get; set; }
    public Guid JobPostingId { get; set; }
    public Guid StudentProfileId { get; set; }
    public string? CoverMessage { get; set; }
    public JobApplicationStatus Status { get; set; }
    public AdminReviewStatus AdminReviewStatus { get; set; } = AdminReviewStatus.NotReviewed;
    public string? AdminComment { get; set; }
    public EmployerApplicationStatus EmployerStatus { get; set; } = EmployerApplicationStatus.NotVisible;
    public DateTime AppliedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? AdminReviewedAt { get; set; }
    public DateTime? EmployerReviewedAt { get; set; }
    public DateTime? InterviewRequestedAt { get; set; }
    public DateTime? ContactReleasedAt { get; set; }
    public string? ContactReleasedByAdminId { get; set; }
    public bool IsActive { get; set; } = true;

    public JobPosting JobPosting { get; set; } = null!;
    public StudentProfile StudentProfile { get; set; } = null!;
    public ICollection<ContactRelease> ContactReleases { get; set; } = [];
    public ICollection<ModeratedMessage> ModeratedMessages { get; set; } = [];
}
