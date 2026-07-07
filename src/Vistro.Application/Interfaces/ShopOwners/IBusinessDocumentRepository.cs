using Vistro.Domain.Entities;

namespace Vistro.Application.Interfaces.ShopOwners;

public interface IBusinessDocumentRepository
{
    Task<IReadOnlyCollection<BusinessDocument>> GetByShopOwnerProfileIdAsync(Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<BusinessDocument?> GetActiveByIdAsync(Guid id, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task AddAsync(BusinessDocument document, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
