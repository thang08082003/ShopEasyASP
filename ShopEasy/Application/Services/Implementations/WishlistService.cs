using Application.Common.Interfaces;
using Application.DTOs.Wishlist;
using Domain.Entities;

namespace Application.Services.Implementations;

public class WishlistService : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;
    private readonly IProductRepository _productRepository;

    public WishlistService(IWishlistRepository wishlistRepository, IProductRepository productRepository)
    {
        _wishlistRepository = wishlistRepository;
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<WishlistItemDto>> GetWishlistAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var items = await _wishlistRepository.GetByUserAsync(userId, cancellationToken);
        return items.Select(item => MapToDto(item)).ToList();
    }

    public async Task<WishlistItemDto> AddAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found.");

        var existing = await _wishlistRepository.GetByUserAndProductAsync(userId, productId, cancellationToken);
        if (existing is null)
        {
            existing = new WishlistItem
            {
                UserId = userId,
                ProductId = productId
            };
            await _wishlistRepository.AddAsync(existing, cancellationToken);
            await _wishlistRepository.SaveChangesAsync(cancellationToken);
        }

        return MapToDto(existing, product);
    }

    public async Task<bool> RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
    {
        var item = await _wishlistRepository.GetByUserAndProductAsync(userId, productId, cancellationToken);
        if (item is null) return false;

        await _wishlistRepository.DeleteAsync(item, cancellationToken);
        await _wishlistRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static WishlistItemDto MapToDto(WishlistItem item, Product? product = null)
    {
        product ??= item.Product ?? new Product { Name = string.Empty, Price = 0 };
        return new WishlistItemDto(item.Id, item.ProductId, product.Name, product.Price, product.ThumbnailUrl);
    }
}
