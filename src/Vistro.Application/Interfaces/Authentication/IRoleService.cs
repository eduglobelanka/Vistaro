using Vistro.Application.DTOs.Roles;

namespace Vistro.Application.Interfaces.Authentication;

public interface IRoleService
{
    Task<IReadOnlyCollection<RoleResponse>> GetRolesAsync(CancellationToken cancellationToken);
    Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken);
    Task AssignRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken);
    Task RemoveRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken);
}
