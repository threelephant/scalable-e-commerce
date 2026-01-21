namespace Catalog.Api.Dtos;

public record CategoryDto(
    Guid Id,
    string Name,
    string Slug,
    Guid? ParentId,
    int ProductCount
);

public record CategoryTreeDto(
    Guid Id,
    string Name,
    string Slug,
    IEnumerable<CategoryTreeDto> Children
);
