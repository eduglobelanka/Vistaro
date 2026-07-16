namespace Vistro.Application.DTOs.JobApplications;

public sealed class SendModeratedMessageDto
{
    public Guid JobApplicationId { get; init; }
    public string MessageText { get; init; } = string.Empty;
}
