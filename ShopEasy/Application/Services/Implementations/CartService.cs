using Application.Common.Interfaces;
using Application.DTOs.Cart;
using Domain.Entities;

namespace Application.Services.Implementations;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<CartItemDto>> GetCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var items = await _cartRepository.GetByUserAsync(userId, cancellationToken);
        return items.Select(item => MapToDto(item)).ToList();
    }

    public async Task<CartItemDto> AddOrUpdateAsync(Guid userId, CartUpdateRequestDto request, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found.");

        var existing = await _cartRepository.GetByUserAndProductAsync(userId, request.ProductId, cancellationToken);
        if (existing is null)
        {
            existing = new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                Quantity = Math.Max(1, request.Quantity)
            };
            await _cartRepository.AddAsync(existing, cancellationToken);
        }
        else
        {
            existing.Quantity = Math.Max(1, request.Quantity);
            await _cartRepository.UpdateAsync(existing, cancellationToken);
        }

        await _cartRepository.SaveChangesAsync(cancellationToken);
        return MapToDto(existing, product);
    }

    public async Task<bool> RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
    {
        var item = await _cartRepository.GetByUserAndProductAsync(userId, productId, cancellationToken);
        if (item is null) return false;

        await _cartRepository.DeleteAsync(item, cancellationToken);
        await _cartRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ClearAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var items = await _cartRepository.GetByUserAsync(userId, cancellationToken);
        foreach (var item in items)
        {
            await _cartRepository.DeleteAsync(item, cancellationToken);
        }

        await _cartRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CartItemDto MapToDto(CartItem item, Product? product = null)
    {
        product ??= item.Product ?? new Product { Name = string.Empty, Price = 0 };
        return new CartItemDto(item.Id, item.ProductId, product.Name, product.Price, item.Quantity, product.ThumbnailUrl);
    }
}
