using Application.Common.Interfaces;
using Application.DTOs.Orders;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<OrderDto> CheckoutAsync(Guid userId, CheckoutRequestDto request, CancellationToken cancellationToken = default)
    {
        var cartItems = await _cartRepository.GetByUserAsync(userId, cancellationToken);
        if (cartItems.Count == 0)
        {
            throw new InvalidOperationException("Cart is empty.");
        }

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Pending,
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}"
        };

        foreach (var cartItem in cartItems)
        {
            var product = await _productRepository.GetByIdAsync(cartItem.ProductId, cancellationToken)
                ?? throw new InvalidOperationException("Product missing during checkout.");

            if (product.Stock < cartItem.Quantity)
            {
                throw new InvalidOperationException($"Not enough stock for {product.Name}.");
            }

            product.Stock -= cartItem.Quantity;
            await _productRepository.UpdateAsync(product, cancellationToken);

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = cartItem.Quantity,
                UnitPrice = product.Price
            };

            order.Items.Add(orderItem);
        }

        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        await _orderRepository.AddAsync(order, cancellationToken);

        foreach (var cartItem in cartItems)
        {
            await _cartRepository.DeleteAsync(cartItem, cancellationToken);
        }

        await _orderRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetByUserAsync(userId, cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    private static OrderDto MapToDto(Order order)
    {
        var items = order.Items.Select(oi => new OrderItemDto(oi.Id, oi.ProductId, oi.Product?.Name ?? string.Empty, oi.Quantity, oi.UnitPrice)).ToList();
        return new OrderDto(order.Id, order.OrderNumber, order.TotalAmount, order.Status, order.CreatedAtUtc, items);
    }
}
