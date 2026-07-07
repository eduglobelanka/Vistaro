using AutoMapper;
using Vistro.Application.DTOs.Students;
using Vistro.Domain.Entities;

namespace Vistro.Application.Mapping;

public sealed class StudentMappingProfile : Profile
{
    public StudentMappingProfile()
    {
        CreateMap<StudentProfile, StudentProfileResponseDto>();
        CreateMap<StudentProfile, AvailableStudentSearchResultDto>()
            .ForMember(destination => destination.StudentProfileId, options => options.MapFrom(source => source.Id));
    }
}
