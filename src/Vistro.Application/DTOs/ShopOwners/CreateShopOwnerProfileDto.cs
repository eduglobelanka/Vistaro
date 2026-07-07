namespace Vistro.Application.DTOs.ShopOwners;

public sealed class CreateShopOwnerProfileDto
{
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string ShopName { get; init; } = string.Empty;
    public string BusinessType { get; init; } = string.Empty;
    public string ShopAddress { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public string? PremisesLicenceNumber { get; init; }
    public bool ConsentToFollowUkEmploymentLaw { get; init; }
}
