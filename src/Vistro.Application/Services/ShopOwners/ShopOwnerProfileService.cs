using AutoMapper;
using FluentValidation;
using Vistro.Application.DTOs.ShopOwners;
using Vistro.Application.Interfaces.Files;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;

namespace Vistro.Application.Services.ShopOwners;

public sealed class ShopOwnerProfileService(
    IShopOwnerProfileRepository shopOwnerProfileRepository,
    IBusinessDocumentRepository businessDocumentRepository,
    IFileStorageService fileStorageService,
    IMapper mapper,
    IValidator<CreateShopOwnerProfileDto> createProfileValidator,
    IValidator<UpdateShopOwnerProfileDto> updateProfileValidator,
    IValidator<UploadBusinessDocumentDto> uploadBusinessDocumentValidator)
    : IShopOwnerProfileService
{
    public async Task<ShopOwnerProfileResponseDto> CreateProfileAsync(
        string userId,
        CreateShopOwnerProfileDto request,
        CancellationToken cancellationToken)
    {
        await createProfileValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (await shopOwnerProfileRepository.ExistsForUserAsync(userId, cancellationToken))
        {
            throw new InvalidOperationException("Shop owner profile already exists.");
        }

        var profile = new ShopOwnerProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            ShopName = request.ShopName.Trim(),
            BusinessType = request.BusinessType.Trim(),
            ShopAddress = request.ShopAddress.Trim(),
            City = request.City.Trim(),
            Postcode = request.Postcode.Trim().ToUpperInvariant(),
            PremisesLicenceNumber = NormalizeOptional(request.PremisesLicenceNumber),
            BusinessVerificationStatus = BusinessVerificationStatus.Pending,
            ConsentToFollowUkEmploymentLaw = request.ConsentToFollowUkEmploymentLaw,
            IsProfileCompleted = true,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await shopOwnerProfileRepository.AddAsync(profile, cancellationToken);
        await shopOwnerProfileRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<ShopOwnerProfileResponseDto>(profile);
    }

    public async Task<ShopOwnerProfileResponseDto?> GetProfileAsync(string userId, CancellationToken cancellationToken)
    {
        var profile = await shopOwnerProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        return profile is null ? null : mapper.Map<ShopOwnerProfileResponseDto>(profile);
    }

    public async Task<ShopOwnerProfileResponseDto> UpdateProfileAsync(
        string userId,
        UpdateShopOwnerProfileDto request,
        CancellationToken cancellationToken)
    {
        await updateProfileValidator.ValidateAndThrowAsync(request, cancellationToken);

        var profile = await GetRequiredProfileAsync(userId, cancellationToken);

        profile.FullName = request.FullName.Trim();
        profile.Email = request.Email.Trim();
        profile.PhoneNumber = request.PhoneNumber.Trim();
        profile.ShopName = request.ShopName.Trim();
        profile.BusinessType = request.BusinessType.Trim();
        profile.ShopAddress = request.ShopAddress.Trim();
        profile.City = request.City.Trim();
        profile.Postcode = request.Postcode.Trim().ToUpperInvariant();
        profile.PremisesLicenceNumber = NormalizeOptional(request.PremisesLicenceNumber);
        profile.ConsentToFollowUkEmploymentLaw = request.ConsentToFollowUkEmploymentLaw;
        profile.IsProfileCompleted = true;
        profile.UpdatedAt = DateTime.UtcNow;

        await shopOwnerProfileRepository.SaveChangesAsync(cancellationToken);
        return mapper.Map<ShopOwnerProfileResponseDto>(profile);
    }

    public async Task DeleteProfileAsync(string userId, CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        profile.IsActive = false;
        profile.UpdatedAt = DateTime.UtcNow;

        await shopOwnerProfileRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<BusinessDocumentResponseDto> UploadBusinessDocumentAsync(
        string userId,
        UploadBusinessDocumentDto request,
        CancellationToken cancellationToken)
    {
        await uploadBusinessDocumentValidator.ValidateAndThrowAsync(request, cancellationToken);

        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var storedFile = await fileStorageService.StoreBusinessDocumentAsync(
            profile.Id,
            request.OriginalFileName,
            request.ContentType,
            request.Content,
            cancellationToken);

        var document = new BusinessDocument
        {
            Id = Guid.NewGuid(),
            ShopOwnerProfileId = profile.Id,
            FileName = storedFile.FileName,
            OriginalFileName = Path.GetFileName(request.OriginalFileName),
            FilePath = storedFile.FilePath,
            ContentType = request.ContentType,
            FileSize = request.FileSize,
            UploadedAt = DateTime.UtcNow,
            VerificationStatus = DocumentVerificationStatus.Pending,
            IsActive = true
        };

        await businessDocumentRepository.AddAsync(document, cancellationToken);
        await businessDocumentRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<BusinessDocumentResponseDto>(document);
    }

    public async Task<IReadOnlyCollection<BusinessDocumentResponseDto>> GetBusinessDocumentsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var documents = await businessDocumentRepository.GetByShopOwnerProfileIdAsync(profile.Id, cancellationToken);

        return mapper.Map<IReadOnlyCollection<BusinessDocumentResponseDto>>(documents);
    }

    public async Task DeleteBusinessDocumentAsync(string userId, Guid documentId, CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var document = await businessDocumentRepository.GetActiveByIdAsync(documentId, profile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Business document was not found.");

        document.IsActive = false;
        await businessDocumentRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<ShopOwnerProfile> GetRequiredProfileAsync(string userId, CancellationToken cancellationToken)
    {
        return await shopOwnerProfileRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
