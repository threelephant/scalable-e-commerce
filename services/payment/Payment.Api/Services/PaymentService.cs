using Payment.Api.Data;
using Payment.Api.Dtos;
using Payment.Api.Models;

namespace Payment.Api.Services;

public interface IPaymentService
{
    Task<AuthorizePaymentResponse> AuthorizeAsync(AuthorizePaymentRequest request);
    Task<PaymentDto?> GetByIdAsync(Guid id);
    Task<PaymentDto?> GetByOrderIdAsync(Guid orderId);
}

public class PaymentService : IPaymentService
{
    private readonly PaymentDbContext _db;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(PaymentDbContext db, ILogger<PaymentService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<AuthorizePaymentResponse> AuthorizeAsync(AuthorizePaymentRequest request)
    {
        _logger.LogInformation("Processing payment authorization for order {OrderId}, amount {Amount} {Currency}",
            request.OrderId, request.Amount, request.Currency);

        // Stub: Always authorize successfully
        // In Phase 4, this will integrate with real payment providers
        var payment = new PaymentEntity
        {
            Id = Guid.NewGuid(),
            OrderId = request.OrderId,
            Provider = "stub",
            Status = PaymentStatus.Authorized,
            Amount = request.Amount,
            Currency = request.Currency,
            ProviderRef = $"STUB-{Guid.NewGuid():N}".ToUpper()[..20],
            CreatedAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Payment {PaymentId} authorized for order {OrderId} with ref {ProviderRef}",
            payment.Id, request.OrderId, payment.ProviderRef);

        return new AuthorizePaymentResponse(
            payment.Id,
            payment.Status.ToString(),
            payment.ProviderRef,
            null
        );
    }

    public async Task<PaymentDto?> GetByIdAsync(Guid id)
    {
        var payment = await _db.Payments.FindAsync(id);
        return payment == null ? null : ToDto(payment);
    }

    public async Task<PaymentDto?> GetByOrderIdAsync(Guid orderId)
    {
        var payment = _db.Payments.FirstOrDefault(p => p.OrderId == orderId);
        return payment == null ? null : ToDto(payment);
    }

    private static PaymentDto ToDto(PaymentEntity payment) => new(
        payment.Id,
        payment.OrderId,
        payment.Provider,
        payment.Status.ToString(),
        payment.Amount,
        payment.Currency,
        payment.ProviderRef,
        payment.CreatedAt
    );
}
