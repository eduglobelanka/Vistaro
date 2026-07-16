namespace Vistro.Application.DTOs.JobApplications;

public sealed class ContactReleaseResponseDto
{
    public Guid Id { get; init; }
    public Guid StudentProfileId { get; init; }
    public Guid ShopOwnerProfileId { get; init; }
    public Guid JobApplicationId { get; init; }
    public string ApprovedByAdminId { get; init; } = string.Empty;
    public string ReleasedFields { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime ApprovedAt { get; init; }
}
