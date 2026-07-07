using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.Auth;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Application.Interfaces.Authentication;
using Vistro.Domain.Enums;
using Vistro.Infrastructure.Persistence;

namespace Vistro.Infrastructure.Identity;

internal sealed class AuthService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    VistroDbContext dbContext,
    JwtTokenService jwtTokenService,
    IAuditLogService auditLogService)
    : IAuthService
{
    private static readonly string[] PublicRegistrationRoles = [UserRole.Student, UserRole.ShopOwner];

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var role = NormalizeRole(request.Role);
        if (!PublicRegistrationRoles.Contains(role))
        {
            throw new InvalidOperationException("Only Student and ShopOwner registrations are allowed.");
        }

        if (!await roleManager.RoleExistsAsync(role))
        {
            throw new InvalidOperationException($"Role '{role}' has not been configured.");
        }

        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName,
            EmailConfirmed = false,
            PhoneNumberConfirmed = false,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        EnsureSucceeded(createResult);

        var roleResult = await userManager.AddToRoleAsync(user, role);
        EnsureSucceeded(roleResult);

        return await CreateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var validPassword = await userManager.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        await auditLogService.LogAsync(user.Id, "Login", nameof(ApplicationUser), user.Id, "User logged in.", null, cancellationToken);
        return await CreateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var tokenHash = RefreshTokenHasher.Hash(request.RefreshToken);
        var refreshToken = await dbContext.RefreshTokens
            .Include(token => token.User)
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null || !refreshToken.IsActive || !refreshToken.User.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        refreshToken.RevokedAtUtc = DateTime.UtcNow;
        return await CreateAuthResponseAsync(refreshToken.User, cancellationToken);
    }

    public async Task RevokeRefreshTokenAsync(RevokeRefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var tokenHash = RefreshTokenHasher.Hash(request.RefreshToken);
        var refreshToken = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null)
        {
            return;
        }

        refreshToken.RevokedAtUtc ??= DateTime.UtcNow;
        await auditLogService.LogAsync(refreshToken.UserId, "Logout", nameof(RefreshToken), refreshToken.Id.ToString(), "Refresh token was revoked.", null, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserSummary> GetCurrentUserAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedAccessException("User not found.");

        return await MapUserAsync(user);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var accessToken = await jwtTokenService.CreateAccessTokenAsync(user);
        var refreshToken = jwtTokenService.CreateRefreshToken(user.Id);

        dbContext.RefreshTokens.Add(refreshToken.RefreshToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            accessToken.Token,
            refreshToken.Token,
            accessToken.ExpiresAtUtc,
            refreshToken.RefreshToken.ExpiresAtUtc,
            await MapUserAsync(user));
    }

    private async Task<UserSummary> MapUserAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new UserSummary(user.Id, user.FullName, user.Email ?? string.Empty, user.PhoneNumber, roles.ToArray());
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
