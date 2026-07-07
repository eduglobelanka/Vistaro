using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class JobApplication
{
    public Guid Id { get; set; }
    public Guid JobPostingId { get; set; }
    public Guid StudentProfileId { get; set; }
    public string? CoverMessage { get; set; }
    public JobApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public JobPosting JobPosting { get; set; } = null!;
    public StudentProfile StudentProfile { get; set; } = null!;
}
