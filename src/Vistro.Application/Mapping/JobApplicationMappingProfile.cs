using AutoMapper;
using Vistro.Application.DTOs.JobApplications;
using Vistro.Domain.Entities;

namespace Vistro.Application.Mapping;

public sealed class JobApplicationMappingProfile : Profile
{
    public JobApplicationMappingProfile()
    {
        CreateMap<JobApplication, JobApplicationResponseDto>()
            .ForMember(destination => destination.JobTitle, options => options.MapFrom(source => source.JobPosting.JobTitle))
            .ForMember(destination => destination.JobCategory, options => options.MapFrom(source => source.JobPosting.JobCategory))
            .ForMember(destination => destination.JobCity, options => options.MapFrom(source => source.JobPosting.City))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.JobPosting.ShopOwnerProfile.ShopName))
            .ForMember(destination => destination.StudentFullName, options => options.MapFrom(source => source.StudentProfile.FullName))
            .ForMember(destination => destination.CandidateCode, options => options.MapFrom(source => $"CAND-{source.StudentProfileId.ToString().Substring(0, 8).ToUpperInvariant()}"))
            .ForMember(destination => destination.StudentEmail, options => options.Ignore())
            .ForMember(destination => destination.StudentPhoneNumber, options => options.Ignore())
            .ForMember(destination => destination.IsContactReleased, options => options.MapFrom(source => source.ContactReleasedAt != null))
            .ForMember(destination => destination.StudentCity, options => options.MapFrom(source => source.StudentProfile.City));
    }
}
