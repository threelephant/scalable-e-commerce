using Payment.Api.Dtos;
using Payment.Api.Services;

namespace Payment.Api.Endpoints;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("").WithTags("Payments");

        // POST /authorize - Authorize a payment (stub - always succeeds)
        group.MapPost("/authorize", async (AuthorizePaymentRequest request, IPaymentService paymentService) =>
        {
            if (request.Amount <= 0)
            {
                return Results.BadRequest(new { error = "Amount must be greater than zero" });
            }

            var result = await paymentService.AuthorizeAsync(request);
            return Results.Ok(result);
        })
        .WithName("AuthorizePayment")
        .WithDescription("Authorize a payment for an order (stub implementation)");

        // GET /{id} - Get payment by ID
        group.MapGet("/{id:guid}", async (Guid id, IPaymentService paymentService) =>
        {
            var payment = await paymentService.GetByIdAsync(id);
            return payment == null
                ? Results.NotFound(new { error = "Payment not found" })
                : Results.Ok(payment);
        })
        .WithName("GetPaymentById")
        .WithDescription("Get payment details by ID");

        // GET /order/{orderId} - Get payment by order ID
        group.MapGet("/order/{orderId:guid}", async (Guid orderId, IPaymentService paymentService) =>
        {
            var payment = await paymentService.GetByOrderIdAsync(orderId);
            return payment == null
                ? Results.NotFound(new { error = "Payment not found for order" })
                : Results.Ok(payment);
        })
        .WithName("GetPaymentByOrderId")
        .WithDescription("Get payment details by order ID");
    }
}
