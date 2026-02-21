using Application.DTOs.Orders;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly ShopEasyDbContext _db;

    public DashboardController(ShopEasyDbContext db)
    {
        _db = db;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        // Metrics
        var totalRevenue = await _db.Orders.SumAsync(o => o.TotalAmount, cancellationToken);
        var totalOrders = await _db.Orders.CountAsync(cancellationToken);
        var totalProducts = await _db.Products.CountAsync(cancellationToken);
        var totalUsers = await _db.Users.CountAsync(cancellationToken);

        // Daily revenue (last 7 days)
        var since = DateTime.UtcNow.Date.AddDays(-6);
        var dailyRevenueData = await _db.Orders
            .Where(o => o.CreatedAtUtc >= since)
            .GroupBy(o => o.CreatedAtUtc.Date)
            .Select(g => new
            {
                date = g.Key,
                revenue = g.Sum(o => o.TotalAmount),
                orders = g.Count()
            })
            .OrderBy(x => x.date)
            .ToListAsync(cancellationToken);

        var dailyRevenue = dailyRevenueData
            .Select(x => new
            {
                date = x.date.ToString("yyyy-MM-dd"),
                x.revenue,
                x.orders
            })
            .ToList();

        // Order status breakdown
        var orderStatusBreakdown = await _db.Orders
            .GroupBy(o => o.Status.ToString())
            .Select(g => new { status = g.Key, count = g.Count() })
            .ToListAsync(cancellationToken);

        // Recent orders
        var recentOrders = await _db.Orders
            .OrderByDescending(o => o.CreatedAtUtc)
            .Take(5)
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                totalAmount = o.TotalAmount,
                status = o.Status.ToString(),
                createdAt = o.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var response = new
        {
            metrics = new
            {
                totalRevenue,
                totalOrders,
                totalProducts,
                totalUsers
            },
            dailyRevenue,
            orderStatusBreakdown,
            recentOrders
        };

        return Ok(response);
    }
}
