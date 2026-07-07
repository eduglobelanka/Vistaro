using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.ShopOwners;

public sealed class ShopOwnerProfileResponseDto
{
    public Guid Id { get; init; }
    public string UserId { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string ShopName { get; init; } = string.Empty;
    public string BusinessType { get; init; } = string.Empty;
    public string ShopAddress { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public string? PremisesLicenceNumber { get; init; }
    public BusinessVerificationStatus BusinessVerificationStatus { get; init; }
    public bool ConsentToFollowUkEmploymentLaw { get; init; }
    public bool IsProfileCompleted { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public bool IsActive { get; init; }
}
