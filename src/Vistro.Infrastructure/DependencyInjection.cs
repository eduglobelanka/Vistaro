using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Vistro.Application.Interfaces.Admin;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Application.Interfaces.Authentication;
using Vistro.Application.Interfaces.Files;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Application.Interfaces.Messages;
using Vistro.Application.Interfaces.Notifications;
using Vistro.Application.Interfaces.Security;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Application.Interfaces.Students;
using Vistro.Infrastructure.Admin;
using Vistro.Infrastructure.AuditLogs;
using Vistro.Infrastructure.Files;
using Vistro.Infrastructure.Identity;
using Vistro.Infrastructure.Persistence;
using Vistro.Infrastructure.Persistence.Repositories;
using Vistro.Infrastructure.Notifications;
using Vistro.Infrastructure.Security;

namespace Vistro.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddDataProtection();

        services.AddDbContext<VistroDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<VistroDbContext>()
            .AddDefaultTokenProviders();

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration is missing.");

        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
        {
            throw new InvalidOperationException("JWT SecretKey is missing.");
        }

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();

        services.AddScoped<JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IIdentitySeeder, IdentitySeeder>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEmailService, NoOpEmailService>();
        services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();
        services.AddScoped<IShopOwnerProfileRepository, ShopOwnerProfileRepository>();
        services.AddScoped<IBusinessDocumentRepository, BusinessDocumentRepository>();
        services.AddScoped<IJobPostingRepository, JobPostingRepository>();
        services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IFileStorageService>(serviceProvider =>
        {
            var provider = configuration["FileStorage:Provider"]
                ?? configuration["FileStorageProvider"];

            if (string.Equals(provider, "AzureBlob", StringComparison.OrdinalIgnoreCase))
            {
                return ActivatorUtilities.CreateInstance<AzureBlobFileStorageService>(serviceProvider);
            }

            return ActivatorUtilities.CreateInstance<LocalFileStorageService>(serviceProvider);
        });
        services.AddScoped<ISensitiveDataProtector, DataProtectionSensitiveDataProtector>();

        return services;
    }
}
