using AutoMapper;
using Vistro.Application.DTOs.Messages;
using Vistro.Domain.Entities;

namespace Vistro.Application.Mapping;

public sealed class MessageMappingProfile : Profile
{
    public MessageMappingProfile()
    {
        CreateMap<Message, MessageResponseDto>()
            .ForMember(destination => destination.StudentFullName, options => options.MapFrom(source => source.StudentProfile.FullName))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopOwnerProfile.ShopName))
            .ForMember(destination => destination.RelatedJobTitle, options => options.MapFrom(source => source.RelatedJobPosting == null ? null : source.RelatedJobPosting.JobTitle));
    }
}
