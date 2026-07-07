using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.Roles;
using Vistro.Application.Interfaces.Authentication;
using Vistro.Domain.Enums;

namespace Vistro.Infrastructure.Identity;

internal sealed class RoleService(
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager)
    : IRoleService
{
    public async Task<IReadOnlyCollection<RoleResponse>> GetRolesAsync(CancellationToken cancellationToken)
    {
        return await roleManager.Roles
            .OrderBy(role => role.Name)
            .Select(role => new RoleResponse(role.Id, role.Name ?? string.Empty))
            .ToListAsync(cancellationToken);
    }

    public async Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken)
    {
        var roleName = NormalizeRole(request.Name);
        if (!UserRole.All.Contains(roleName))
        {
            throw new InvalidOperationException("Only the configured application roles are allowed.");
        }

        if (await roleManager.RoleExistsAsync(roleName))
        {
            throw new InvalidOperationException($"Role '{roleName}' already exists.");
        }

        var role = new IdentityRole(roleName);
        var result = await roleManager.CreateAsync(role);
        EnsureSucceeded(result);

        return new RoleResponse(role.Id, role.Name ?? roleName);
    }

    public async Task AssignRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId)
            ?? throw new InvalidOperationException("User not found.");

        var roleName = NormalizeRole(request.Role);
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            throw new InvalidOperationException($"Role '{roleName}' does not exist.");
        }

        if (await userManager.IsInRoleAsync(user, roleName))
        {
            return;
        }

        var result = await userManager.AddToRoleAsync(user, roleName);
        EnsureSucceeded(result);
    }

    public async Task RemoveRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId)
            ?? throw new InvalidOperationException("User not found.");

        var roleName = NormalizeRole(request.Role);
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            return;
        }

        var result = await userManager.RemoveFromRoleAsync(user, roleName);
        EnsureSucceeded(result);
    }

    private static string NormalizeRole(string role)
    {
        if (string.Equals(role, "shop owner", StringComparison.OrdinalIgnoreCase))
        {
            return UserRole.ShopOwner;
        }

        return UserRole.All.FirstOrDefault(knownRole =>
            string.Equals(knownRole, role, StringComparison.OrdinalIgnoreCase)) ?? role;
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}
