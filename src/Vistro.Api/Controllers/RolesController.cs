using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Application.DTOs.Roles;
using Vistro.Application.Interfaces.Authentication;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Roles = UserRole.Admin)]
public sealed class RolesController(IRoleService roleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<RoleResponse>>> GetRoles(
        CancellationToken cancellationToken)
    {
        var roles = await roleService.GetRolesAsync(cancellationToken);
        return Ok(roles);
    }

    [HttpPost]
    public async Task<ActionResult<RoleResponse>> CreateRole(
        CreateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var role = await roleService.CreateRoleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRoles), routeValues: null, value: role);
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignRole(
        AssignRoleRequest request,
        CancellationToken cancellationToken)
    {
        await roleService.AssignRoleAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPost("remove")]
    public async Task<IActionResult> RemoveRole(
        AssignRoleRequest request,
        CancellationToken cancellationToken)
    {
        await roleService.RemoveRoleAsync(request, cancellationToken);
        return NoContent();
    }
}
