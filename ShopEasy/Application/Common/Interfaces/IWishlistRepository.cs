using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IWishlistRepository : IRepository<WishlistItem>
{
    Task<WishlistItem?> GetByUserAndProductAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WishlistItem>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
