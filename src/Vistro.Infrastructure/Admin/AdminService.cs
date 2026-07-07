using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.Admin;
using Vistro.Application.DTOs.AuditLogs;
using Vistro.Application.Interfaces.Admin;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Application.Interfaces.Notifications;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;
using Vistro.Infrastructure.Identity;
using Vistro.Infrastructure.Persistence;

namespace Vistro.Infrastructure.Admin;

internal sealed class AdminService(
    VistroDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    IValidator<AdminQueryDto> queryValidator,
    IValidator<AdminCommentDto> commentValidator,
    IAuditLogService auditLogService,
    INotificationService notificationService)
    : IAdminService
{
    public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken)
    {
        return new AdminDashboardStatsDto
        {
            TotalUsers = await dbContext.Users.CountAsync(cancellationToken),
            ActiveUsers = await dbContext.Users.CountAsync(user => user.IsActive, cancellationToken),
            Students = await dbContext.StudentProfiles.CountAsync(profile => profile.IsActive, cancellationToken),
            ShopOwners = await dbContext.ShopOwnerProfiles.CountAsync(profile => profile.IsActive, cancellationToken),
            PendingShopOwners = await dbContext.ShopOwnerProfiles.CountAsync(profile => profile.IsActive && profile.BusinessVerificationStatus == BusinessVerificationStatus.Pending, cancellationToken),
            ApprovedShopOwners = await dbContext.ShopOwnerProfiles.CountAsync(profile => profile.IsActive && profile.BusinessVerificationStatus == BusinessVerificationStatus.Approved, cancellationToken),
            PendingBusinessDocuments = await dbContext.BusinessDocuments.CountAsync(document => document.IsActive && document.VerificationStatus == DocumentVerificationStatus.Pending, cancellationToken),
            PublishedJobPostings = await dbContext.JobPostings.CountAsync(job => job.IsActive && job.Status == JobPostingStatus.Published, cancellationToken),
            PendingJobApplications = await dbContext.JobApplications.CountAsync(application => application.IsActive && application.Status == JobApplicationStatus.Pending, cancellationToken),
            ActiveMessages = await dbContext.Messages.CountAsync(message => message.IsActive, cancellationToken)
        };
    }

    public async Task<AdminPagedResponseDto<AdminUserResponseDto>> GetUsersAsync(AdminQueryDto query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);

        var usersQuery = dbContext.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            usersQuery = usersQuery.Where(user =>
                user.FullName.Contains(search)
                || (user.Email != null && user.Email.Contains(search))
                || (user.PhoneNumber != null && user.PhoneNumber.Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (query.Status.Equals("active", StringComparison.OrdinalIgnoreCase))
            {
                usersQuery = usersQuery.Where(user => user.IsActive);
            }
            else if (query.Status.Equals("inactive", StringComparison.OrdinalIgnoreCase))
            {
                usersQuery = usersQuery.Where(user => !user.IsActive);
            }
        }

        var users = await usersQuery
            .OrderByDescending(user => user.CreatedAt)
            .Page(query, out var totalCount)
            .ToListAsync(cancellationToken);

        return await ToPagedAsync(users, totalCount, query, ToUserResponseAsync);
    }

    public async Task<AdminUserResponseDto> GetUserAsync(string id, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new InvalidOperationException("User was not found.");

        return await ToUserResponseAsync(user);
    }

    public async Task<AdminUserResponseDto> ActivateUserAsync(string id, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new InvalidOperationException("User was not found.");

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
        await auditLogService.LogAsync("admin", "UserActivation", nameof(ApplicationUser), user.Id, "User was activated.", null, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return await ToUserResponseAsync(user);
    }

    public async Task<AdminUserResponseDto> DeactivateUserAsync(string id, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new InvalidOperationException("User was not found.");

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
        await auditLogService.LogAsync("admin", "UserDeactivation", nameof(ApplicationUser), user.Id, "User was deactivated.", null, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return await ToUserResponseAsync(user);
    }

    public async Task<AdminUserResponseDto> DeleteUserAsync(string id, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new InvalidOperationException("User was not found.");

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
        await auditLogService.LogAsync("admin", "UserDeleted", nameof(ApplicationUser), user.Id, "User was soft deleted.", null, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return await ToUserResponseAsync(user);
    }

    public async Task<AdminPagedResponseDto<AdminShopOwnerResponseDto>> GetShopOwnersAsync(AdminQueryDto query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);
        var source = dbContext.ShopOwnerProfiles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            source = source.Where(profile => profile.FullName.Contains(search) || profile.Email.Contains(search) || profile.ShopName.Contains(search));
        }

        if (TryParseEnum<BusinessVerificationStatus>(query.Status, out var status))
        {
            source = source.Where(profile => profile.BusinessVerificationStatus == status);
        }

        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source.OrderByDescending(profile => profile.CreatedAt).SkipRows(query).Take(query.PageSize).Select(profile => ToShopOwnerResponse(profile)).ToListAsync(cancellationToken);
        return ToPaged(items, totalCount, query);
    }

    public async Task<AdminShopOwnerResponseDto> GetShopOwnerAsync(Guid id, CancellationToken cancellationToken)
    {
        var profile = await dbContext.ShopOwnerProfiles.AsNoTracking().FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");
        return ToShopOwnerResponse(profile);
    }

    public Task<AdminShopOwnerResponseDto> ApproveShopOwnerAsync(Guid id, CancellationToken cancellationToken)
    {
        return UpdateShopOwnerStatusAsync(id, BusinessVerificationStatus.Approved, null, cancellationToken);
    }

    public async Task<AdminShopOwnerResponseDto> RejectShopOwnerAsync(Guid id, AdminCommentDto request, CancellationToken cancellationToken)
    {
        await commentValidator.ValidateAndThrowAsync(request, cancellationToken);
        return await UpdateShopOwnerStatusAsync(id, BusinessVerificationStatus.Rejected, request.AdminComment, cancellationToken);
    }

    public async Task<AdminPagedResponseDto<AdminBusinessDocumentResponseDto>> GetBusinessDocumentsAsync(AdminQueryDto query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);
        var source = dbContext.BusinessDocuments.Include(document => document.ShopOwnerProfile).AsNoTracking().AsQueryable();
        if (TryParseEnum<DocumentVerificationStatus>(query.Status, out var status))
        {
            source = source.Where(document => document.VerificationStatus == status);
        }

        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source.OrderByDescending(document => document.UploadedAt).SkipRows(query).Take(query.PageSize).Select(document => ToBusinessDocumentResponse(document)).ToListAsync(cancellationToken);
        return ToPaged(items, totalCount, query);
    }

    public Task<AdminBusinessDocumentResponseDto> ApproveBusinessDocumentAsync(Guid id, CancellationToken cancellationToken)
    {
        return UpdateBusinessDocumentStatusAsync(id, DocumentVerificationStatus.Approved, null, cancellationToken);
    }

    public async Task<AdminBusinessDocumentResponseDto> RejectBusinessDocumentAsync(Guid id, AdminCommentDto request, CancellationToken cancellationToken)
    {
        await commentValidator.ValidateAndThrowAsync(request, cancellationToken);
        return await UpdateBusinessDocumentStatusAsync(id, DocumentVerificationStatus.Rejected, request.AdminComment, cancellationToken);
    }

    public async Task<AdminPagedResponseDto<AdminJobPostingResponseDto>> GetJobPostingsAsync(AdminQueryDto query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);
        var source = dbContext.JobPostings.Include(job => job.ShopOwnerProfile).AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            source = source.Where(job => job.JobTitle.Contains(search) || job.JobCategory.Contains(search) || job.ShopOwnerProfile.ShopName.Contains(search));
        }

        if (TryParseEnum<JobPostingStatus>(query.Status, out var status))
        {
            source = source.Where(job => job.Status == status);
        }

        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source.OrderByDescending(job => job.CreatedAt).SkipRows(query).Take(query.PageSize).Select(job => ToJobPostingResponse(job)).ToListAsync(cancellationToken);
        return ToPaged(items, totalCount, query);
    }

    public Task<AdminJobPostingResponseDto> ApproveJobPostingAsync(Guid id, CancellationToken cancellationToken)
    {
        return UpdateJobPostingAsync(id, JobPostingStatus.Published, true, cancellationToken);
    }

    public Task<AdminJobPostingResponseDto> CloseJobPostingAsync(Guid id, CancellationToken cancellationToken)
    {
        return UpdateJobPostingAsync(id, JobPostingStatus.Closed, true, cancellationToken);
    }

    public Task<AdminJobPostingResponseDto> DeactivateJobPostingAsync(Guid id, CancellationToken cancellationToken)
    {
        return UpdateJobPostingAsync(id, null, false, cancellationToken);
    }

    public Task<AdminJobPostingResponseDto> DeleteJobPostingAsync(Guid id, CancellationToken cancellationToken)
    {
        return UpdateJobPostingAsync(id, null, false, cancellationToken);
    }

    public async Task<AdminPagedResponseDto<AdminJobApplicationResponseDto>> GetJobApplicationsAsync(AdminQueryDto query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);
        var source = dbContext.JobApplications
            .Include(application => application.StudentProfile)
            .Include(application => application.JobPosting)
            .ThenInclude(job => job.ShopOwnerProfile)
            .AsNoTracking()
            .AsQueryable();

        if (TryParseEnum<JobApplicationStatus>(query.Status, out var status))
        {
            source = source.Where(application => application.Status == status);
        }

        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source.OrderByDescending(application => application.AppliedAt).SkipRows(query).Take(query.PageSize).Select(application => ToJobApplicationResponse(application)).ToListAsync(cancellationToken);
        return ToPaged(items, totalCount, query);
    }

    public async Task<AdminPagedResponseDto<AdminMessageResponseDto>> GetMessagesAsync(AdminQueryDto query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);
        var source = dbContext.Messages.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            source = source.Where(message => message.MessageText.Contains(search));
        }

        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source
            .OrderByDescending(message => message.CreatedAt)
            .SkipRows(query)
            .Take(query.PageSize)
            .Select(message => new AdminMessageResponseDto
            {
                Id = message.Id,
                SenderUserId = message.SenderUserId,
                ReceiverUserId = message.ReceiverUserId,
                MessageText = message.MessageText,
                MessageType = message.MessageType,
                InvitationStatus = message.InvitationStatus,
                IsRead = message.IsRead,
                CreatedAt = message.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ToPaged(items, totalCount, query);
    }

    public async Task<IReadOnlyCollection<AuditLogResponseDto>> GetAuditLogsAsync(int count, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(count, 1, 100);
        return await dbContext.AuditLogs
            .AsNoTracking()
            .OrderByDescending(auditLog => auditLog.CreatedAt)
            .Take(take)
            .Select(auditLog => new AuditLogResponseDto
            {
                Id = auditLog.Id,
                UserId = auditLog.UserId,
                Action = auditLog.Action,
                Entity = auditLog.Entity,
                EntityId = auditLog.EntityId,
                Description = auditLog.Description,
                IPAddress = auditLog.IPAddress,
                CreatedAt = auditLog.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<AdminShopOwnerResponseDto> UpdateShopOwnerStatusAsync(Guid id, BusinessVerificationStatus status, string? adminComment, CancellationToken cancellationToken)
    {
        var profile = await dbContext.ShopOwnerProfiles.FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");
        profile.BusinessVerificationStatus = status;
        profile.AdminComment = string.IsNullOrWhiteSpace(adminComment) ? null : adminComment.Trim();
        profile.UpdatedAt = DateTime.UtcNow;
        await notificationService.CreateAsync(
            profile.UserId,
            status == BusinessVerificationStatus.Approved ? "Business approved" : "Business rejected",
            status == BusinessVerificationStatus.Approved
                ? "Your shop owner business profile has been approved."
                : $"Your shop owner business profile was rejected. {profile.AdminComment}",
            status == BusinessVerificationStatus.Approved ? "BusinessApproved" : "BusinessRejected",
            cancellationToken);
        await auditLogService.LogAsync(
            "admin",
            status == BusinessVerificationStatus.Approved ? "AdminApproval" : "AdminRejection",
            nameof(ShopOwnerProfile),
            profile.Id.ToString(),
            $"Shop owner profile status updated to {status}.",
            null,
            cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToShopOwnerResponse(profile);
    }

    private async Task<AdminBusinessDocumentResponseDto> UpdateBusinessDocumentStatusAsync(Guid id, DocumentVerificationStatus status, string? adminComment, CancellationToken cancellationToken)
    {
        var document = await dbContext.BusinessDocuments.Include(document => document.ShopOwnerProfile).FirstOrDefaultAsync(document => document.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Business document was not found.");
        document.VerificationStatus = status;
        document.AdminComment = string.IsNullOrWhiteSpace(adminComment) ? null : adminComment.Trim();
        document.UpdatedAt = DateTime.UtcNow;
        await notificationService.CreateAsync(
            document.ShopOwnerProfile.UserId,
            status == DocumentVerificationStatus.Approved ? "Business document approved" : "Business document rejected",
            status == DocumentVerificationStatus.Approved
                ? "Your uploaded business document has been approved."
                : $"Your uploaded business document was rejected. {document.AdminComment}",
            status == DocumentVerificationStatus.Approved ? "BusinessDocumentApproved" : "BusinessDocumentRejected",
            cancellationToken);
        await auditLogService.LogAsync(
            "admin",
            status == DocumentVerificationStatus.Approved ? "AdminApproval" : "AdminRejection",
            nameof(BusinessDocument),
            document.Id.ToString(),
            $"Business document status updated to {status}.",
            null,
            cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToBusinessDocumentResponse(document);
    }

    private async Task<AdminJobPostingResponseDto> UpdateJobPostingAsync(Guid id, JobPostingStatus? status, bool? isActive, CancellationToken cancellationToken)
    {
        var job = await dbContext.JobPostings.Include(job => job.ShopOwnerProfile).FirstOrDefaultAsync(job => job.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Job posting was not found.");
        if (status.HasValue) job.Status = status.Value;
        if (isActive.HasValue) job.IsActive = isActive.Value;
        job.UpdatedAt = DateTime.UtcNow;
        await auditLogService.LogAsync(
            "admin",
            isActive == false ? "JobDeleted" : $"Job{status}",
            nameof(JobPosting),
            job.Id.ToString(),
            $"Admin updated job posting '{job.JobTitle}'.",
            null,
            cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToJobPostingResponse(job);
    }

    private async Task<AdminUserResponseDto> ToUserResponseAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new AdminUserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = roles.ToArray(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    private static AdminShopOwnerResponseDto ToShopOwnerResponse(ShopOwnerProfile profile) => new()
    {
        Id = profile.Id,
        UserId = profile.UserId,
        FullName = profile.FullName,
        Email = profile.Email,
        PhoneNumber = profile.PhoneNumber,
        ShopName = profile.ShopName,
        BusinessType = profile.BusinessType,
        City = profile.City,
        Postcode = profile.Postcode,
        BusinessVerificationStatus = profile.BusinessVerificationStatus,
        AdminComment = profile.AdminComment,
        IsProfileCompleted = profile.IsProfileCompleted,
        IsActive = profile.IsActive,
        CreatedAt = profile.CreatedAt,
        UpdatedAt = profile.UpdatedAt
    };

    private static AdminBusinessDocumentResponseDto ToBusinessDocumentResponse(BusinessDocument document) => new()
    {
        Id = document.Id,
        ShopOwnerProfileId = document.ShopOwnerProfileId,
        ShopName = document.ShopOwnerProfile.ShopName,
        OriginalFileName = document.OriginalFileName,
        ContentType = document.ContentType,
        FileSize = document.FileSize,
        UploadedAt = document.UploadedAt,
        UpdatedAt = document.UpdatedAt,
        VerificationStatus = document.VerificationStatus,
        AdminComment = document.AdminComment,
        IsActive = document.IsActive
    };

    private static AdminJobPostingResponseDto ToJobPostingResponse(JobPosting job) => new()
    {
        Id = job.Id,
        ShopOwnerProfileId = job.ShopOwnerProfileId,
        ShopName = job.ShopOwnerProfile.ShopName,
        JobTitle = job.JobTitle,
        JobCategory = job.JobCategory,
        City = job.City,
        Postcode = job.Postcode,
        Status = job.Status,
        IsActive = job.IsActive,
        CreatedAt = job.CreatedAt,
        UpdatedAt = job.UpdatedAt
    };

    private static AdminJobApplicationResponseDto ToJobApplicationResponse(JobApplication application) => new()
    {
        Id = application.Id,
        JobPostingId = application.JobPostingId,
        JobTitle = application.JobPosting.JobTitle,
        StudentProfileId = application.StudentProfileId,
        StudentFullName = application.StudentProfile.FullName,
        ShopName = application.JobPosting.ShopOwnerProfile.ShopName,
        Status = application.Status,
        AppliedAt = application.AppliedAt,
        UpdatedAt = application.UpdatedAt,
        IsActive = application.IsActive
    };

    private static bool TryParseEnum<T>(string? value, out T result)
        where T : struct
    {
        return Enum.TryParse(value, true, out result);
    }

    private static AdminPagedResponseDto<T> ToPaged<T>(IReadOnlyCollection<T> items, int totalCount, AdminQueryDto query) => new()
    {
        PageNumber = query.PageNumber,
        PageSize = query.PageSize,
        TotalCount = totalCount,
        TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)query.PageSize),
        Items = items
    };

    private static async Task<AdminPagedResponseDto<AdminUserResponseDto>> ToPagedAsync(
        IReadOnlyCollection<ApplicationUser> users,
        int totalCount,
        AdminQueryDto query,
        Func<ApplicationUser, Task<AdminUserResponseDto>> mapper)
    {
        var items = new List<AdminUserResponseDto>();
        foreach (var user in users)
        {
            items.Add(await mapper(user));
        }

        return ToPaged(items, totalCount, query);
    }
}

internal static class AdminQueryableExtensions
{
    public static IQueryable<T> SkipRows<T>(this IQueryable<T> source, AdminQueryDto query)
    {
        return source.Skip((query.PageNumber - 1) * query.PageSize);
    }

    public static IQueryable<ApplicationUser> Page(
        this IQueryable<ApplicationUser> source,
        AdminQueryDto query,
        out int totalCount)
    {
        totalCount = source.Count();
        return source.SkipRows(query).Take(query.PageSize);
    }
}
