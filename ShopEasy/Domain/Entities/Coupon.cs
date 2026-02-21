using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; } = DiscountType.Percentage;
    public decimal DiscountAmount { get; set; }
    public decimal MinPurchase { get; set; }
    public decimal? MaxDiscount { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UsageLimit { get; set; }
    public int UsageCount { get; set; }
    public List<Guid> AppliedCategoryIds { get; set; } = new();
    public List<Guid> AppliedProductIds { get; set; } = new();
}