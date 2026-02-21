using Application.DTOs.Cart;

namespace Application.Services;

public interface ICartService
{
    Task<IReadOnlyList<CartItemDto>> GetCartAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<CartItemDto> AddOrUpdateAsync(Guid userId, CartUpdateRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task<bool> ClearAsync(Guid userId, CancellationToken cancellationToken = default);
}
