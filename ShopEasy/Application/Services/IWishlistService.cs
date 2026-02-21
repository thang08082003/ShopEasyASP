using Application.DTOs.Wishlist;

namespace Application.Services;

public interface IWishlistService
{
    Task<IReadOnlyList<WishlistItemDto>> GetWishlistAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<WishlistItemDto> AddAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
}
