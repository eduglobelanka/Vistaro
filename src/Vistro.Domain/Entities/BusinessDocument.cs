using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class BusinessDocument
{
    public Guid Id { get; set; }
    public Guid ShopOwnerProfileId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DocumentVerificationStatus VerificationStatus { get; set; } = DocumentVerificationStatus.Pending;
    public string? AdminComment { get; set; }
    public bool IsActive { get; set; } = true;

    public ShopOwnerProfile ShopOwnerProfile { get; set; } = null!;
}
