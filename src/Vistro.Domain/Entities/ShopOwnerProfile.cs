using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class ShopOwnerProfile
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ShopName { get; set; } = string.Empty;
    public string BusinessType { get; set; } = string.Empty;
    public string ShopAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Postcode { get; set; } = string.Empty;
    public string? PremisesLicenceNumber { get; set; }
    public BusinessVerificationStatus BusinessVerificationStatus { get; set; } = BusinessVerificationStatus.Pending;
    public string? AdminComment { get; set; }
    public bool ConsentToFollowUkEmploymentLaw { get; set; }
    public bool IsProfileCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BusinessDocument> BusinessDocuments { get; set; } = [];
    public ICollection<JobPosting> JobPostings { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
    public ICollection<Conversation> Conversations { get; set; } = [];
    public ICollection<ContactRelease> ContactReleases { get; set; } = [];
}
