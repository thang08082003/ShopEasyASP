namespace Application.DTOs.Products;

public record ProductDto(
    Guid Id,
    string Name,
    string Slug,
    string Description,
    decimal Price,
    int Stock,
    string? ThumbnailUrl,
    Guid CategoryId,
    IReadOnlyList<string> ImageUrls,
    double AverageRating,
    int ReviewCount);

public record ProductCreateUpdateDto(
    string Name,
    string Slug,
    string Description,
    decimal Price,
    int Stock,
    string? ThumbnailUrl,
    Guid CategoryId,
    IReadOnlyList<string> ImageUrls);
