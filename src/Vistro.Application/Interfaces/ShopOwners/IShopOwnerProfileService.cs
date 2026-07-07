using Vistro.Application.DTOs.ShopOwners;

namespace Vistro.Application.Interfaces.ShopOwners;

public interface IShopOwnerProfileService
{
    Task<ShopOwnerProfileResponseDto> CreateProfileAsync(string userId, CreateShopOwnerProfileDto request, CancellationToken cancellationToken);
    Task<ShopOwnerProfileResponseDto?> GetProfileAsync(string userId, CancellationToken cancellationToken);
    Task<ShopOwnerProfileResponseDto> UpdateProfileAsync(string userId, UpdateShopOwnerProfileDto request, CancellationToken cancellationToken);
    Task DeleteProfileAsync(string userId, CancellationToken cancellationToken);
    Task<BusinessDocumentResponseDto> UploadBusinessDocumentAsync(string userId, UploadBusinessDocumentDto request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<BusinessDocumentResponseDto>> GetBusinessDocumentsAsync(string userId, CancellationToken cancellationToken);
    Task DeleteBusinessDocumentAsync(string userId, Guid documentId, CancellationToken cancellationToken);
}
