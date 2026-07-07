using System.ComponentModel.DataAnnotations;

namespace Vistro.Application.DTOs.Roles;

public sealed class AssignRoleRequest
{
    [Required]
    public string UserId { get; init; } = string.Empty;

    [Required]
    public string Role { get; init; } = string.Empty;
}
