using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Vistro.Domain.Entities;
using Vistro.Infrastructure.Identity;

namespace Vistro.Infrastructure.Persistence;

public sealed class VistroDbContext(DbContextOptions<VistroDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<ShopOwnerProfile> ShopOwnerProfiles => Set<ShopOwnerProfile>();
    public DbSet<BusinessDocument> BusinessDocuments => Set<BusinessDocument>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<JobInvitation> JobInvitations => Set<JobInvitation>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ContactRelease> ContactReleases => Set<ContactRelease>();
    public DbSet<ModeratedMessage> ModeratedMessages => Set<ModeratedMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.FullName).HasMaxLength(150).IsRequired();
            entity.Property(user => user.IsActive).HasDefaultValue(true);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(token => token.Id);
            entity.Property(token => token.TokenHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(token => token.TokenHash).IsUnique();
            entity.HasOne(token => token.User)
                .WithMany(user => user.RefreshTokens)
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.UserId).HasMaxLength(450).IsRequired();
            entity.HasIndex(profile => profile.UserId)
                .IsUnique()
                .HasFilter("[IsActive] = 1");
            entity.Property(profile => profile.FullName).HasMaxLength(150).IsRequired();
            entity.Property(profile => profile.Email).HasMaxLength(256).IsRequired();
            entity.Property(profile => profile.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(profile => profile.UniversityName).HasMaxLength(200).IsRequired();
            entity.Property(profile => profile.City).HasMaxLength(100).IsRequired();
            entity.Property(profile => profile.Postcode).HasMaxLength(12).IsRequired();
            entity.Property(profile => profile.RightToWorkShareCode).HasMaxLength(1024);
            entity.Property(profile => profile.PreferredJobCategories).HasMaxLength(500);
            entity.Property(profile => profile.ExpectedHourlyRate).HasPrecision(18, 2);
            entity.Property(profile => profile.CreatedAt).IsRequired();
            entity.Property(profile => profile.IsActive).HasDefaultValue(true);

            entity.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<StudentProfile>(profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ShopOwnerProfile>(entity =>
        {
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.UserId).HasMaxLength(450).IsRequired();
            entity.HasIndex(profile => profile.UserId)
                .IsUnique()
                .HasFilter("[IsActive] = 1");
            entity.Property(profile => profile.FullName).HasMaxLength(150).IsRequired();
            entity.Property(profile => profile.Email).HasMaxLength(256).IsRequired();
            entity.Property(profile => profile.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(profile => profile.ShopName).HasMaxLength(200).IsRequired();
            entity.Property(profile => profile.BusinessType).HasMaxLength(100).IsRequired();
            entity.Property(profile => profile.ShopAddress).HasMaxLength(300).IsRequired();
            entity.Property(profile => profile.City).HasMaxLength(100).IsRequired();
            entity.Property(profile => profile.Postcode).HasMaxLength(12).IsRequired();
            entity.Property(profile => profile.PremisesLicenceNumber).HasMaxLength(100);
            entity.Property(profile => profile.AdminComment).HasMaxLength(1000);
            entity.Property(profile => profile.BusinessVerificationStatus).IsRequired();
            entity.Property(profile => profile.IsActive).HasDefaultValue(true);

            entity.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<ShopOwnerProfile>(profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(profile => profile.BusinessDocuments)
                .WithOne(document => document.ShopOwnerProfile)
                .HasForeignKey(document => document.ShopOwnerProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(profile => profile.JobPostings)
                .WithOne(jobPosting => jobPosting.ShopOwnerProfile)
                .HasForeignKey(jobPosting => jobPosting.ShopOwnerProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BusinessDocument>(entity =>
        {
            entity.HasKey(document => document.Id);
            entity.Property(document => document.FileName).HasMaxLength(255).IsRequired();
            entity.Property(document => document.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(document => document.FilePath).HasMaxLength(1000).IsRequired();
            entity.Property(document => document.ContentType).HasMaxLength(100).IsRequired();
            entity.Property(document => document.AdminComment).HasMaxLength(1000);
            entity.Property(document => document.VerificationStatus).IsRequired();
            entity.Property(document => document.IsActive).HasDefaultValue(true);
            entity.HasIndex(document => document.ShopOwnerProfileId);
        });

        builder.Entity<JobPosting>(entity =>
        {
            entity.HasKey(jobPosting => jobPosting.Id);
            entity.Property(jobPosting => jobPosting.JobTitle).HasMaxLength(200).IsRequired();
            entity.Property(jobPosting => jobPosting.Description).HasMaxLength(4000).IsRequired();
            entity.Property(jobPosting => jobPosting.JobCategory).HasMaxLength(100).IsRequired();
            entity.Property(jobPosting => jobPosting.EmploymentType).IsRequired();
            entity.Property(jobPosting => jobPosting.ContractType).IsRequired();
            entity.Property(jobPosting => jobPosting.SalaryType).IsRequired();
            entity.Property(jobPosting => jobPosting.SalaryAmount).HasPrecision(18, 2);
            entity.Property(jobPosting => jobPosting.HoursPerWeek).HasPrecision(5, 2);
            entity.Property(jobPosting => jobPosting.Location).HasMaxLength(300).IsRequired();
            entity.Property(jobPosting => jobPosting.City).HasMaxLength(100).IsRequired();
            entity.Property(jobPosting => jobPosting.Postcode).HasMaxLength(12).IsRequired();
            entity.Property(jobPosting => jobPosting.Status).IsRequired();
            entity.Property(jobPosting => jobPosting.CreatedAt).IsRequired();
            entity.Property(jobPosting => jobPosting.IsActive).HasDefaultValue(true);
            entity.HasIndex(jobPosting => jobPosting.ShopOwnerProfileId);
            entity.HasIndex(jobPosting => new { jobPosting.Status, jobPosting.IsActive });

            entity.HasMany(jobPosting => jobPosting.JobApplications)
                .WithOne(application => application.JobPosting)
                .HasForeignKey(application => application.JobPostingId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(jobPosting => jobPosting.RelatedMessages)
                .WithOne(message => message.RelatedJobPosting)
                .HasForeignKey(message => message.RelatedJobPostingId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<JobApplication>(entity =>
        {
            entity.HasKey(application => application.Id);
            entity.Property(application => application.CoverMessage).HasMaxLength(1000);
            entity.Property(application => application.Status).IsRequired();
            entity.Property(application => application.AdminReviewStatus).IsRequired();
            entity.Property(application => application.AdminComment).HasMaxLength(1000);
            entity.Property(application => application.EmployerStatus).IsRequired();
            entity.Property(application => application.ContactReleasedByAdminId).HasMaxLength(450);
            entity.Property(application => application.AppliedAt).IsRequired();
            entity.Property(application => application.IsActive).HasDefaultValue(true);
            entity.HasIndex(application => application.JobPostingId);
            entity.HasIndex(application => application.StudentProfileId);
            entity.HasIndex(application => application.Status);
            entity.HasIndex(application => application.AdminReviewStatus);
            entity.HasIndex(application => application.EmployerStatus);
            entity.HasIndex(application => new { application.JobPostingId, application.StudentProfileId })
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            entity.HasOne(application => application.StudentProfile)
                .WithMany(student => student.JobApplications)
                .HasForeignKey(application => application.StudentProfileId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<ContactRelease>(entity =>
        {
            entity.HasKey(contactRelease => contactRelease.Id);
            entity.Property(contactRelease => contactRelease.ApprovedByAdminId).HasMaxLength(450).IsRequired();
            entity.Property(contactRelease => contactRelease.ReleasedFields).HasMaxLength(500).IsRequired();
            entity.Property(contactRelease => contactRelease.Reason).HasMaxLength(1000).IsRequired();
            entity.Property(contactRelease => contactRelease.ApprovedAt).IsRequired();
            entity.HasIndex(contactRelease => contactRelease.StudentProfileId);
            entity.HasIndex(contactRelease => contactRelease.ShopOwnerProfileId);
            entity.HasIndex(contactRelease => contactRelease.JobApplicationId);
            entity.HasIndex(contactRelease => new { contactRelease.JobApplicationId, contactRelease.ShopOwnerProfileId })
                .IsUnique();

            entity.HasOne(contactRelease => contactRelease.StudentProfile)
                .WithMany(student => student.ContactReleases)
                .HasForeignKey(contactRelease => contactRelease.StudentProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(contactRelease => contactRelease.ShopOwnerProfile)
                .WithMany(shopOwner => shopOwner.ContactReleases)
                .HasForeignKey(contactRelease => contactRelease.ShopOwnerProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(contactRelease => contactRelease.JobApplication)
                .WithMany(application => application.ContactReleases)
                .HasForeignKey(contactRelease => contactRelease.JobApplicationId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<ModeratedMessage>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.Property(message => message.SenderUserId).HasMaxLength(450).IsRequired();
            entity.Property(message => message.ReceiverUserId).HasMaxLength(450).IsRequired();
            entity.Property(message => message.MessageText).HasMaxLength(2000).IsRequired();
            entity.Property(message => message.ModerationStatus).IsRequired();
            entity.Property(message => message.ReviewedByAdminId).HasMaxLength(450);
            entity.Property(message => message.RejectionReason).HasMaxLength(1000);
            entity.Property(message => message.CreatedAt).IsRequired();
            entity.Property(message => message.IsActive).HasDefaultValue(true);
            entity.HasIndex(message => message.SenderUserId);
            entity.HasIndex(message => message.ReceiverUserId);
            entity.HasIndex(message => message.JobApplicationId);
            entity.HasIndex(message => message.ModerationStatus);

            entity.HasOne(message => message.JobApplication)
                .WithMany(application => application.ModeratedMessages)
                .HasForeignKey(message => message.JobApplicationId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<Message>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.HasIndex(message => message.ConversationId);
            entity.Property(message => message.SenderUserId).HasMaxLength(450).IsRequired();
            entity.Property(message => message.ReceiverUserId).HasMaxLength(450).IsRequired();
            entity.Property(message => message.MessageText).HasMaxLength(2000).IsRequired();
            entity.Property(message => message.MessageType).IsRequired();
            entity.Property(message => message.InvitationStatus).IsRequired();
            entity.Property(message => message.CreatedAt).IsRequired();
            entity.Property(message => message.IsActive).HasDefaultValue(true);
            entity.HasIndex(message => message.SenderUserId);
            entity.HasIndex(message => message.ReceiverUserId);
            entity.HasIndex(message => message.StudentProfileId);
            entity.HasIndex(message => message.ShopOwnerProfileId);
            entity.HasIndex(message => message.RelatedJobPostingId);

            entity.HasOne(message => message.StudentProfile)
                .WithMany(student => student.Messages)
                .HasForeignKey(message => message.StudentProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(message => message.ShopOwnerProfile)
                .WithMany(shopOwner => shopOwner.Messages)
                .HasForeignKey(message => message.ShopOwnerProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(message => message.Conversation)
                .WithMany(conversation => conversation.Messages)
                .HasForeignKey(message => message.ConversationId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<Conversation>(entity =>
        {
            entity.HasKey(conversation => conversation.Id);
            entity.Property(conversation => conversation.CreatedAt).IsRequired();
            entity.Property(conversation => conversation.IsActive).HasDefaultValue(true);
            entity.HasIndex(conversation => new { conversation.StudentProfileId, conversation.ShopOwnerProfileId })
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            entity.HasOne(conversation => conversation.StudentProfile)
                .WithMany(student => student.Conversations)
                .HasForeignKey(conversation => conversation.StudentProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(conversation => conversation.ShopOwnerProfile)
                .WithMany(shopOwner => shopOwner.Conversations)
                .HasForeignKey(conversation => conversation.ShopOwnerProfileId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<JobInvitation>(entity =>
        {
            entity.HasKey(invitation => invitation.Id);
            entity.Property(invitation => invitation.Status).IsRequired();
            entity.Property(invitation => invitation.SentAt).IsRequired();
            entity.Property(invitation => invitation.IsActive).HasDefaultValue(true);
            entity.HasIndex(invitation => invitation.ConversationId);
            entity.HasIndex(invitation => invitation.JobPostingId);
            entity.HasIndex(invitation => new { invitation.ConversationId, invitation.JobPostingId })
                .IsUnique()
                .HasFilter("[IsActive] = 1 AND [Status] = 2");

            entity.HasOne(invitation => invitation.Conversation)
                .WithMany(conversation => conversation.JobInvitations)
                .HasForeignKey(invitation => invitation.ConversationId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(invitation => invitation.JobPosting)
                .WithMany(job => job.JobInvitations)
                .HasForeignKey(invitation => invitation.JobPostingId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasKey(notification => notification.Id);
            entity.Property(notification => notification.UserId).HasMaxLength(450).IsRequired();
            entity.Property(notification => notification.Title).HasMaxLength(200).IsRequired();
            entity.Property(notification => notification.Message).HasMaxLength(1000).IsRequired();
            entity.Property(notification => notification.NotificationType).HasMaxLength(100).IsRequired();
            entity.Property(notification => notification.CreatedAt).IsRequired();
            entity.Property(notification => notification.IsActive).HasDefaultValue(true);
            entity.HasIndex(notification => notification.UserId);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(auditLog => auditLog.Id);
            entity.Property(auditLog => auditLog.UserId).HasMaxLength(450).IsRequired();
            entity.Property(auditLog => auditLog.Action).HasMaxLength(100).IsRequired();
            entity.Property(auditLog => auditLog.Entity).HasMaxLength(100).IsRequired();
            entity.Property(auditLog => auditLog.EntityId).HasMaxLength(100);
            entity.Property(auditLog => auditLog.Description).HasMaxLength(1000).IsRequired();
            entity.Property(auditLog => auditLog.IPAddress).HasMaxLength(64);
            entity.Property(auditLog => auditLog.CreatedAt).IsRequired();
            entity.HasIndex(auditLog => auditLog.UserId);
            entity.HasIndex(auditLog => auditLog.CreatedAt);
        });
    }
}
