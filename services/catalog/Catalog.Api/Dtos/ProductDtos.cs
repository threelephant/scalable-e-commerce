namespace Catalog.Api.Dtos;

public record ProductDto(
    Guid Id,
    string Sku,
    string Name,
    string? Description,
    decimal Price,
    string Currency,
    Guid? CategoryId,
    string? CategoryName,
    string? ImageUrl,
    DateTime CreatedAt
);

public record ProductListResponse(
    IEnumerable<ProductDto> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);

public record ProductQueryParams(
    string? Query = null,
    Guid? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 20,
    string Sort = "newest"
);
