using Domain.Enums;

namespace Application.DTOs.Orders;

public record OrderItemDto(Guid Id, Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);

public record OrderDto(Guid Id, string OrderNumber, decimal TotalAmount, OrderStatus Status, DateTime CreatedAtUtc, IReadOnlyList<OrderItemDto> Items);

public record CheckoutRequestDto(string ShippingAddress, string PhoneNumber);
