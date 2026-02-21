using Application.Common.Interfaces;
using Application.DTOs.Coupons;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services.Implementations;

public class CouponService : ICouponService
{
    private readonly ICouponRepository _couponRepository;

    public CouponService(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public async Task<IReadOnlyList<CouponDto>> GetCouponsAsync(CancellationToken cancellationToken = default)
    {
        var coupons = await _couponRepository.ListAsync(cancellationToken: cancellationToken);
        return coupons.Select(MapToDto).ToList();
    }

    public async Task<CouponDto?> GetCouponAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var coupon = await _couponRepository.GetByIdAsync(id, cancellationToken);
        return coupon is null ? null : MapToDto(coupon);
    }

    public async Task<CouponDto> CreateAsync(CouponCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureCodeIsUnique(dto.Code, cancellationToken);

        var coupon = MapFromDto(dto);
        await _couponRepository.AddAsync(coupon, cancellationToken);
        await _couponRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(coupon);
    }

    public async Task<CouponDto?> UpdateAsync(Guid id, CouponCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var coupon = await _couponRepository.GetByIdAsync(id, cancellationToken);
        if (coupon is null) return null;

        if (!string.Equals(coupon.Code, dto.Code, StringComparison.OrdinalIgnoreCase))
        {
            await EnsureCodeIsUnique(dto.Code, cancellationToken, id);
        }

        coupon.Code = dto.Code.Trim();
        coupon.Description = dto.Description;
        coupon.DiscountType = dto.DiscountType;
        coupon.DiscountAmount = dto.DiscountAmount;
        coupon.MinPurchase = dto.MinPurchase;
        coupon.MaxDiscount = dto.MaxDiscount;
        coupon.StartDateUtc = dto.StartDateUtc;
        coupon.EndDateUtc = dto.EndDateUtc;
        coupon.IsActive = dto.IsActive;
        coupon.UsageLimit = dto.UsageLimit;
        coupon.AppliedCategoryIds = dto.AppliedCategoryIds.ToList();
        coupon.AppliedProductIds = dto.AppliedProductIds.ToList();

        await _couponRepository.UpdateAsync(coupon, cancellationToken);
        await _couponRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(coupon);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var coupon = await _couponRepository.GetByIdAsync(id, cancellationToken);
        if (coupon is null) return false;

        await _couponRepository.DeleteAsync(coupon, cancellationToken);
        await _couponRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<CouponApplyResultDto?> ApplyAsync(CouponApplyRequestDto request, CancellationToken cancellationToken = default)
    {
        var coupon = await _couponRepository.GetByCodeAsync(request.Code, cancellationToken);
        if (coupon is null) return null;

        if (!coupon.IsActive || coupon.StartDateUtc > DateTime.UtcNow || coupon.EndDateUtc < DateTime.UtcNow)
        {
            return null;
        }

        if (coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
        {
            return null;
        }

        if (request.CartTotal < coupon.MinPurchase)
        {
            return null;
        }

        var discount = coupon.DiscountType switch
        {
            DiscountType.Percentage => Math.Min(request.CartTotal * coupon.DiscountAmount / 100m, coupon.MaxDiscount ?? decimal.MaxValue),
            DiscountType.FixedAmount => Math.Min(coupon.DiscountAmount, coupon.MaxDiscount ?? coupon.DiscountAmount),
            _ => 0m
        };

        var totalAfter = Math.Max(0, request.CartTotal - discount);

        coupon.UsageCount += 1;
        await _couponRepository.UpdateAsync(coupon, cancellationToken);
        await _couponRepository.SaveChangesAsync(cancellationToken);

        return new CouponApplyResultDto(coupon.Code, discount, totalAfter);
    }

    private async Task EnsureCodeIsUnique(string code, CancellationToken cancellationToken, Guid? ignoreId = null)
    {
        var existing = await _couponRepository.GetByCodeAsync(code, cancellationToken);
        if (existing is not null && existing.Id != ignoreId)
        {
            throw new InvalidOperationException("Coupon code already exists.");
        }
    }

    private static CouponDto MapToDto(Coupon coupon) => new(
        coupon.Id,
        coupon.Code,
        coupon.Description,
        coupon.DiscountType,
        coupon.DiscountAmount,
        coupon.MinPurchase,
        coupon.MaxDiscount,
        coupon.StartDateUtc,
        coupon.EndDateUtc,
        coupon.IsActive,
        coupon.UsageLimit,
        coupon.UsageCount,
        coupon.AppliedCategoryIds,
        coupon.AppliedProductIds);

    private static Coupon MapFromDto(CouponCreateUpdateDto dto) => new()
    {
        Code = dto.Code.Trim(),
        Description = dto.Description,
        DiscountType = dto.DiscountType,
        DiscountAmount = dto.DiscountAmount,
        MinPurchase = dto.MinPurchase,
        MaxDiscount = dto.MaxDiscount,
        StartDateUtc = dto.StartDateUtc,
        EndDateUtc = dto.EndDateUtc,
        IsActive = dto.IsActive,
        UsageLimit = dto.UsageLimit,
        AppliedCategoryIds = dto.AppliedCategoryIds.ToList(),
        AppliedProductIds = dto.AppliedProductIds.ToList()
    };
}