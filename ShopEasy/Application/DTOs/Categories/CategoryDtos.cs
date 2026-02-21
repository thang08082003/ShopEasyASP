namespace Application.DTOs.Categories;

public record CategoryDto(Guid Id, string Name, string Slug, string? Description, Guid? ParentCategoryId);

public record CategoryCreateUpdateDto(string Name, string Slug, string? Description, Guid? ParentCategoryId);
