using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CouponRepository : RepositoryBase<Coupon>, ICouponRepository
{
    private readonly ShopEasyDbContext _dbContext;

    public CouponRepository(ShopEasyDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Coupons
            .FirstOrDefaultAsync(c => c.Code.ToLower() == code.ToLower(), cancellationToken);
    }
}