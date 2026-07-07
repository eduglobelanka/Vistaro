namespace Vistro.Domain.Entities;

public sealed class Conversation
{
    public Guid Id { get; set; }
    public Guid StudentProfileId { get; set; }
    public Guid ShopOwnerProfileId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public StudentProfile StudentProfile { get; set; } = null!;
    public ShopOwnerProfile ShopOwnerProfile { get; set; } = null!;
    public ICollection<Message> Messages { get; set; } = [];
    public ICollection<JobInvitation> JobInvitations { get; set; } = [];
}
