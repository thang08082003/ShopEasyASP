using Domain.Enums;

namespace Application.DTOs.Coupons;

public record CouponDto(
    Guid Id,
    string Code,
    string? Description,
    DiscountType DiscountType,
    decimal DiscountAmount,
    decimal MinPurchase,
    decimal? MaxDiscount,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool IsActive,
    int? UsageLimit,
    int UsageCount,
    IReadOnlyList<Guid> AppliedCategoryIds,
    IReadOnlyList<Guid> AppliedProductIds);

public record CouponCreateUpdateDto(
    string Code,
    string? Description,
    DiscountType DiscountType,
    decimal DiscountAmount,
    decimal MinPurchase,
    decimal? MaxDiscount,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool IsActive,
    int? UsageLimit,
    IReadOnlyList<Guid> AppliedCategoryIds,
    IReadOnlyList<Guid> AppliedProductIds);

public record CouponApplyRequestDto(string Code, decimal CartTotal);

public record CouponApplyResultDto(string Code, decimal DiscountAmount, decimal CartTotalAfterDiscount);