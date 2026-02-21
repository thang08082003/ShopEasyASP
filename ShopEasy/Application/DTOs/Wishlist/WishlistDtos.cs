namespace Application.DTOs.Wishlist;

public record WishlistItemDto(Guid Id, Guid ProductId, string ProductName, decimal UnitPrice, string? ThumbnailUrl);
