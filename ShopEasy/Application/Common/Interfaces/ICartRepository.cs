using Domain.Entities;

namespace Application.Common.Interfaces;

public interface ICartRepository : IRepository<CartItem>
{
    Task<CartItem?> GetByUserAndProductAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CartItem>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
