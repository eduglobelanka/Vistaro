using Microsoft.EntityFrameworkCore;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Domain.Entities;

namespace Vistro.Infrastructure.Persistence.Repositories;

internal sealed class ShopOwnerProfileRepository(VistroDbContext dbContext) : IShopOwnerProfileRepository
{
    public async Task<ShopOwnerProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken)
    {
        return await dbContext.ShopOwnerProfiles
            .FirstOrDefaultAsync(profile => profile.UserId == userId && profile.IsActive, cancellationToken);
    }

    public async Task<ShopOwnerProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.ShopOwnerProfiles
            .FirstOrDefaultAsync(profile => profile.Id == id && profile.IsActive, cancellationToken);
    }

    public async Task<bool> ExistsForUserAsync(string userId, CancellationToken cancellationToken)
    {
        return await dbContext.ShopOwnerProfiles
            .AnyAsync(profile => profile.UserId == userId && profile.IsActive, cancellationToken);
    }

    public async Task AddAsync(ShopOwnerProfile profile, CancellationToken cancellationToken)
    {
        await dbContext.ShopOwnerProfiles.AddAsync(profile, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
