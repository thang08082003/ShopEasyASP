using Application.Common.Interfaces;
using Application.DTOs.Products;
using Domain.Entities;

namespace Application.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.ListAsync(cancellationToken: cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductDto?> GetProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(ProductCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category not found.");

        var product = new Product
        {
            Name = dto.Name,
            Slug = dto.Slug,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            ThumbnailUrl = dto.ThumbnailUrl,
            CategoryId = category.Id,
            Images = dto.ImageUrls.Select(url => new ProductImage { Url = url }).ToList()
        };

        await _productRepository.AddAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, ProductCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        product.Name = dto.Name;
        product.Slug = dto.Slug;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.ThumbnailUrl = dto.ThumbnailUrl;
        product.CategoryId = dto.CategoryId;

        product.Images.Clear();
        foreach (var url in dto.ImageUrls)
        {
            product.Images.Add(new ProductImage { Url = url, ProductId = product.Id });
        }

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(product);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null) return false;

        await _productRepository.DeleteAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ProductDto MapToDto(Product product)
    {
        var avgRating = product.Reviews.Any() ? product.Reviews.Average(r => r.Rating) : 0;
        return new ProductDto(
            product.Id,
            product.Name,
            product.Slug,
            product.Description,
            product.Price,
            product.Stock,
            product.ThumbnailUrl,
            product.CategoryId,
            product.Images.Select(i => i.Url).ToList(),
            avgRating,
            product.Reviews.Count);
    }
}
