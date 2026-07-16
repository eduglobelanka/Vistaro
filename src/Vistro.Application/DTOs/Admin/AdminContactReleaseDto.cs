namespace Vistro.Application.DTOs.Admin;

public sealed class AdminContactReleaseDto
{
    public string ReleasedFields { get; init; } = "StudentEmail,StudentPhoneNumber";
    public string Reason { get; init; } = string.Empty;
}
