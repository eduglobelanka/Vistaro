using AutoMapper;
using Vistro.Application.DTOs.ShopOwners;
using Vistro.Domain.Entities;

namespace Vistro.Application.Mapping;

public sealed class ShopOwnerMappingProfile : Profile
{
    public ShopOwnerMappingProfile()
    {
        CreateMap<ShopOwnerProfile, ShopOwnerProfileResponseDto>();
        CreateMap<BusinessDocument, BusinessDocumentResponseDto>();
    }
}
