using Vistro.Domain.Entities;

namespace Vistro.Application.Interfaces.ShopOwners;

public interface IShopOwnerProfileRepository
{
    Task<ShopOwnerProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<ShopOwnerProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsForUserAsync(string userId, CancellationToken cancellationToken);
    Task AddAsync(ShopOwnerProfile profile, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
