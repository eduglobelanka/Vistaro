using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class JobPosting
{
    public Guid Id { get; set; }
    public Guid ShopOwnerProfileId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string JobCategory { get; set; } = string.Empty;
    public EmploymentType EmploymentType { get; set; }
    public ContractType ContractType { get; set; }
    public SalaryType SalaryType { get; set; }
    public decimal SalaryAmount { get; set; }
    public decimal HoursPerWeek { get; set; }
    public string Location { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Postcode { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public JobPostingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public ShopOwnerProfile ShopOwnerProfile { get; set; } = null!;
    public ICollection<JobApplication> JobApplications { get; set; } = [];
    public ICollection<Message> RelatedMessages { get; set; } = [];
    public ICollection<JobInvitation> JobInvitations { get; set; } = [];
}
