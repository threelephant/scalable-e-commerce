namespace Order.Api.Dtos;

// Response DTOs
public record OrderDto(
    Guid Id,
    Guid UserId,
    string Status,
    decimal Total,
    string Currency,
    Guid? PaymentId,
    IEnumerable<OrderItemDto> Items,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record OrderItemDto(
    Guid Id,
    string Sku,
    string Name,
    int Quantity,
    decimal UnitPrice,
    string? ImageUrl,
    decimal Subtotal
);

public record OrderSummaryDto(
    Guid Id,
    string Status,
    decimal Total,
    string Currency,
    int ItemCount,
    DateTime CreatedAt
);

public record CheckoutResponse(
    Guid OrderId,
    string Status,
    decimal Total,
    string Currency,
    Guid? PaymentId,
    string Message
);

// Internal DTOs for service communication
public record CartDto(
    Guid UserId,
    IEnumerable<CartItemDto> Items,
    int ItemCount,
    decimal Total
);

public record CartItemDto(
    string Sku,
    string Name,
    decimal Price,
    int Quantity,
    string? ImageUrl,
    decimal Subtotal
);

public record AuthorizePaymentRequest(
    Guid OrderId,
    decimal Amount,
    string Currency
);

public record AuthorizePaymentResponse(
    Guid PaymentId,
    string Status,
    string? ProviderRef,
    string? Error
);
