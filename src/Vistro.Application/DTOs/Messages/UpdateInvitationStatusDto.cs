using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Messages;

public sealed class UpdateInvitationStatusDto
{
    public InvitationStatus InvitationStatus { get; init; }
}
