using Microsoft.EntityFrameworkCore;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Domain.Entities;

namespace Vistro.Infrastructure.Persistence.Repositories;

internal sealed class BusinessDocumentRepository(VistroDbContext dbContext) : IBusinessDocumentRepository
{
    public async Task<IReadOnlyCollection<BusinessDocument>> GetByShopOwnerProfileIdAsync(
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.BusinessDocuments
            .Where(document => document.ShopOwnerProfileId == shopOwnerProfileId && document.IsActive)
            .OrderByDescending(document => document.UploadedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<BusinessDocument?> GetActiveByIdAsync(
        Guid id,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.BusinessDocuments
            .FirstOrDefaultAsync(
                document => document.Id == id &&
                    document.ShopOwnerProfileId == shopOwnerProfileId &&
                    document.IsActive,
                cancellationToken);
    }

    public async Task AddAsync(BusinessDocument document, CancellationToken cancellationToken)
    {
        await dbContext.BusinessDocuments.AddAsync(document, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
