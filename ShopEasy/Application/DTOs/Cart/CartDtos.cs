namespace Application.DTOs.Cart;

public record CartItemDto(Guid Id, Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, string? ThumbnailUrl);

public record CartUpdateRequestDto(Guid ProductId, int Quantity);
