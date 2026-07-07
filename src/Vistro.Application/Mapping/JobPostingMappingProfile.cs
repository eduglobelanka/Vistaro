using AutoMapper;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Domain.Entities;

namespace Vistro.Application.Mapping;

public sealed class JobPostingMappingProfile : Profile
{
    public JobPostingMappingProfile()
    {
        CreateMap<JobPosting, JobPostingResponseDto>();
        CreateMap<JobPosting, JobSearchResultDto>()
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopOwnerProfile.ShopName))
            .ForMember(destination => destination.BusinessType, options => options.MapFrom(source => source.ShopOwnerProfile.BusinessType))
            .ForMember(destination => destination.ShopCity, options => options.MapFrom(source => source.ShopOwnerProfile.City))
            .ForMember(destination => destination.ShopPostcode, options => options.MapFrom(source => source.ShopOwnerProfile.Postcode));
    }
}
