using Application.Common.Security;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopEasyDbContext>();

        await db.Database.MigrateAsync();

        await SeedAdminAsync(db);
        await SeedDefaultsAsync(db);
    }

    private static async Task SeedAdminAsync(ShopEasyDbContext db)
    {
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;

        var admin = new User
        {
            Email = "admin@demo.com",
            FullName = "ShopEasy Admin",
            PasswordHash = PasswordHasher.Hash("Admin@123"),
            Role = UserRole.Admin
        };

        await db.Users.AddAsync(admin);
        await db.SaveChangesAsync();
    }

    private static async Task SeedDefaultsAsync(ShopEasyDbContext db)
    {
        if (!await db.Categories.AnyAsync())
        {
            var cat = new Category { Name = "Default", Slug = "default" };
            await db.Categories.AddAsync(cat);
            await db.SaveChangesAsync();
        }
    }
}
