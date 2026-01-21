using System.ComponentModel.DataAnnotations;

namespace Cart.Api.Dtos;

// Request DTOs
public record AddCartItemRequest(
    [Required] string Sku,
    [Range(1, 100)] int Quantity = 1
);

public record UpdateCartItemRequest(
    [Range(1, 100)] int Quantity
);

// Response DTOs
public record CartItemDto(
    string Sku,
    string Name,
    decimal Price,
    int Quantity,
    string? ImageUrl,
    decimal Subtotal
);

public record CartDto(
    Guid UserId,
    IEnumerable<CartItemDto> Items,
    int ItemCount,
    decimal Total
);

// Internal DTO for Catalog Service response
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
