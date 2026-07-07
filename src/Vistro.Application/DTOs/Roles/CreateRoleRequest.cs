using System.ComponentModel.DataAnnotations;

namespace Vistro.Application.DTOs.Roles;

public sealed class CreateRoleRequest
{
    [Required]
    public string Name { get; init; } = string.Empty;
}
