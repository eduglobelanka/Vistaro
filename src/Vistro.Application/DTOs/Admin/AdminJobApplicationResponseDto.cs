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
    public DateTime AppliedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public bool IsActive { get; init; }
}
