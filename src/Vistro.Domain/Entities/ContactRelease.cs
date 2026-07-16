namespace Vistro.Domain.Entities;

public sealed class ContactRelease
{
    public Guid Id { get; set; }
    public Guid StudentProfileId { get; set; }
    public Guid ShopOwnerProfileId { get; set; }
    public Guid JobApplicationId { get; set; }
    public string ApprovedByAdminId { get; set; } = string.Empty;
    public string ReleasedFields { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime ApprovedAt { get; set; }

    public StudentProfile StudentProfile { get; set; } = null!;
    public ShopOwnerProfile ShopOwnerProfile { get; set; } = null!;
    public JobApplication JobApplication { get; set; } = null!;
}
