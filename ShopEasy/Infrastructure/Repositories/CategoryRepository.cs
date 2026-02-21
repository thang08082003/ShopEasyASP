using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
{
    private readonly ShopEasyDbContext _dbContext;

    public CategoryRepository(ShopEasyDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public override async Task<IReadOnlyList<Category>> ListAsync(System.Linq.Expressions.Expression<Func<Category, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = _dbContext.Categories.Include(c => c.Children);
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);
    }
}
