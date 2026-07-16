using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class StudentProfile
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Postcode { get; set; } = string.Empty;
    public VisaType VisaType { get; set; }
    public EmploymentPreference EmploymentPreference { get; set; }
    public string? RightToWorkShareCode { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public int MaxHoursPerWeek { get; set; }
    public bool ConsentToShareProfile { get; set; }
    public bool IsAvailableForWork { get; set; }
    public string? PreferredJobCategories { get; set; }
    public int? PreferredSearchRadius { get; set; }
    public decimal? ExpectedHourlyRate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<JobApplication> JobApplications { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
    public ICollection<Conversation> Conversations { get; set; } = [];
    public ICollection<ContactRelease> ContactReleases { get; set; } = [];
}
