using System.ComponentModel.DataAnnotations;

namespace Payment.Api.Dtos;

// Request DTOs
public record AuthorizePaymentRequest(
    [Required] Guid OrderId,
    [Required] decimal Amount,
    string Currency = "USD"
);

// Response DTOs
public record PaymentDto(
    Guid Id,
    Guid OrderId,
    string Provider,
    string Status,
    decimal Amount,
    string Currency,
    string? ProviderRef,
    DateTime CreatedAt
);

public record AuthorizePaymentResponse(
    Guid PaymentId,
    string Status,
    string? ProviderRef,
    string? Error
);
