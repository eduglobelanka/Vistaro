namespace Vistro.Application.DTOs.Messages;

public sealed class SendJobInvitationDto
{
    public Guid StudentProfileId { get; init; }
    public Guid JobPostingId { get; init; }
    public string MessageText { get; init; } = string.Empty;
}
