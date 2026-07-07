using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.AuditLogs;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Domain.Entities;
using Vistro.Infrastructure.Persistence;

namespace Vistro.Infrastructure.AuditLogs;

internal sealed class AuditLogService(VistroDbContext dbContext) : IAuditLogService
{
    public async Task LogAsync(
        string userId,
        string action,
        string entity,
        string? entityId,
        string description,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        await dbContext.AuditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Description = description,
            IPAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<AuditLogResponseDto>> GetRecentAsync(int count, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(count, 1, 100);
        return await dbContext.AuditLogs
            .AsNoTracking()
            .OrderByDescending(auditLog => auditLog.CreatedAt)
            .Take(take)
            .Select(auditLog => new AuditLogResponseDto
            {
                Id = auditLog.Id,
                UserId = auditLog.UserId,
                Action = auditLog.Action,
                Entity = auditLog.Entity,
                EntityId = auditLog.EntityId,
                Description = auditLog.Description,
                IPAddress = auditLog.IPAddress,
                CreatedAt = auditLog.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
