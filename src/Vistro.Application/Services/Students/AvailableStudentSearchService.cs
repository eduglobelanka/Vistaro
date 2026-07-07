using AutoMapper;
using FluentValidation;
using Vistro.Application.DTOs.Students;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Enums;

namespace Vistro.Application.Services.Students;

public sealed class AvailableStudentSearchService(
    IStudentProfileRepository studentProfileRepository,
    IShopOwnerProfileRepository shopOwnerProfileRepository,
    IMapper mapper,
    IValidator<AvailableStudentSearchRequestDto> validator)
    : IAvailableStudentSearchService
{
    public async Task<AvailableStudentSearchResponseDto> SearchAsync(
        string shopOwnerUserId,
        AvailableStudentSearchRequestDto request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var shopOwnerProfile = await shopOwnerProfileRepository.GetByUserIdAsync(shopOwnerUserId, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");

        if (shopOwnerProfile.BusinessVerificationStatus != BusinessVerificationStatus.Approved)
        {
            throw new InvalidOperationException("Only approved shop owners can search available students.");
        }

        var (items, totalCount) = await studentProfileRepository.SearchAvailableAsync(request, cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new AvailableStudentSearchResponseDto
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Items = mapper.Map<IReadOnlyCollection<AvailableStudentSearchResultDto>>(items)
        };
    }
}
