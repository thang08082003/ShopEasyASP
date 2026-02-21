using Application.DTOs.Coupons;

namespace Application.Services;

public interface ICouponService
{
    Task<IReadOnlyList<CouponDto>> GetCouponsAsync(CancellationToken cancellationToken = default);
    Task<CouponDto?> GetCouponAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CouponDto> CreateAsync(CouponCreateUpdateDto dto, CancellationToken cancellationToken = default);
    Task<CouponDto?> UpdateAsync(Guid id, CouponCreateUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CouponApplyResultDto?> ApplyAsync(CouponApplyRequestDto request, CancellationToken cancellationToken = default);
}