using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.ShopOwners;

public sealed class BusinessDocumentResponseDto
{
    public Guid Id { get; init; }
    public Guid ShopOwnerProfileId { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSize { get; init; }
    public DateTime UploadedAt { get; init; }
    public DocumentVerificationStatus VerificationStatus { get; init; }
    public string? AdminComment { get; init; }
    public bool IsActive { get; init; }
}
