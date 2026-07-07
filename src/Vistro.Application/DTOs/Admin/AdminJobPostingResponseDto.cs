using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Admin;

public sealed class AdminJobPostingResponseDto
{
    public Guid Id { get; init; }
    public Guid ShopOwnerProfileId { get; init; }
    public string ShopName { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string JobCategory { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public JobPostingStatus Status { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
