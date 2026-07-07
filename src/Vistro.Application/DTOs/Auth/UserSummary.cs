namespace Vistro.Application.DTOs.Auth;

public sealed record UserSummary(
    string Id,
    string FullName,
    string Email,
    string? PhoneNumber,
    IReadOnlyCollection<string> Roles);
