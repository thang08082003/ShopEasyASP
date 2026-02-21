using Application.DTOs.Orders;

namespace Application.Services;

public interface IOrderService
{
    Task<OrderDto> CheckoutAsync(Guid userId, CheckoutRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default);
}
