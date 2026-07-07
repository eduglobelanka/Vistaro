using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Application.Interfaces.Messages;
using Vistro.Application.Mapping;
using Vistro.Application.Services.JobApplications;
using Vistro.Application.Services.JobPostings;
using Vistro.Application.Services.Messages;
using Vistro.Application.Services.ShopOwners;
using Vistro.Application.Services.Students;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Application.Interfaces.Students;

namespace Vistro.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(configuration =>
        {
            configuration.AddProfile<StudentMappingProfile>();
            configuration.AddProfile<ShopOwnerMappingProfile>();
            configuration.AddProfile<JobPostingMappingProfile>();
            configuration.AddProfile<JobApplicationMappingProfile>();
            configuration.AddProfile<MessageMappingProfile>();
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IStudentProfileService, StudentProfileService>();
        services.AddScoped<IAvailableStudentSearchService, AvailableStudentSearchService>();
        services.AddScoped<IShopOwnerProfileService, ShopOwnerProfileService>();
        services.AddScoped<IJobPostingService, JobPostingService>();
        services.AddScoped<IJobSearchService, JobSearchService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();
        services.AddScoped<IMessageService, MessageService>();

        return services;
    }
}
