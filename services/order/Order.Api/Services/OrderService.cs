using Microsoft.EntityFrameworkCore;
using Order.Api.Data;
using Order.Api.Dtos;
using Order.Api.Models;

namespace Order.Api.Services;

public interface IOrderService
{
    Task<CheckoutResponse> CheckoutAsync(Guid userId);
    Task<OrderDto?> GetByIdAsync(Guid orderId, Guid userId);
    Task<IEnumerable<OrderSummaryDto>> GetOrderHistoryAsync(Guid userId);
}

public class OrderService : IOrderService
{
    private readonly OrderDbContext _db;
    private readonly ICartClient _cartClient;
    private readonly IPaymentClient _paymentClient;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        OrderDbContext db,
        ICartClient cartClient,
        IPaymentClient paymentClient,
        ILogger<OrderService> logger)
    {
        _db = db;
        _cartClient = cartClient;
        _paymentClient = paymentClient;
        _logger = logger;
    }

    public async Task<CheckoutResponse> CheckoutAsync(Guid userId)
    {
        _logger.LogInformation("Starting checkout for user {UserId}", userId);

        // Step 1: Get cart
        var cart = await _cartClient.GetCartAsync(userId);
        if (cart == null || !cart.Items.Any())
        {
            _logger.LogWarning("Checkout failed: Cart is empty for user {UserId}", userId);
            return new CheckoutResponse(
                Guid.Empty,
                "Failed",
                0,
                "USD",
                null,
                "Cart is empty"
            );
        }

        _logger.LogInformation("Cart retrieved for user {UserId}: {ItemCount} items, total {Total}",
            userId, cart.ItemCount, cart.Total);

        // Step 2: Create order with CREATED status
        var order = new OrderEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = OrderStatus.Created,
            Total = cart.Total,
            Currency = "USD",
            CreatedAt = DateTime.UtcNow
        };

        // Add items from cart
        foreach (var cartItem in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Sku = cartItem.Sku,
                Name = cartItem.Name,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.Price,
                ImageUrl = cartItem.ImageUrl
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} created for user {UserId}", order.Id, userId);

        // Step 3: Authorize payment (stub - always succeeds)
        order.Status = OrderStatus.PaymentPending;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var paymentResult = await _paymentClient.AuthorizePaymentAsync(order.Id, order.Total, order.Currency);

        if (paymentResult == null || paymentResult.Status != "Authorized")
        {
            // Payment failed
            order.Status = OrderStatus.PaymentFailed;
            order.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            _logger.LogWarning("Payment failed for order {OrderId}: {Error}",
                order.Id, paymentResult?.Error ?? "Unknown error");

            return new CheckoutResponse(
                order.Id,
                order.Status.ToString(),
                order.Total,
                order.Currency,
                null,
                paymentResult?.Error ?? "Payment authorization failed"
            );
        }

        // Step 4: Update order to CONFIRMED
        order.Status = OrderStatus.Confirmed;
        order.PaymentId = paymentResult.PaymentId;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} confirmed with payment {PaymentId}",
            order.Id, paymentResult.PaymentId);

        // Step 5: Clear the cart
        var cartCleared = await _cartClient.ClearCartAsync(userId);
        if (!cartCleared)
        {
            _logger.LogWarning("Failed to clear cart for user {UserId} after order {OrderId}",
                userId, order.Id);
            // Don't fail the order - cart clearing is non-critical
        }

        return new CheckoutResponse(
            order.Id,
            order.Status.ToString(),
            order.Total,
            order.Currency,
            order.PaymentId,
            "Order confirmed successfully"
        );
    }

    public async Task<OrderDto?> GetByIdAsync(Guid orderId, Guid userId)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null)
        {
            return null;
        }

        return ToDto(order);
    }

    public async Task<IEnumerable<OrderSummaryDto>> GetOrderHistoryAsync(Guid userId)
    {
        var orders = await _db.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(o => new OrderSummaryDto(
            o.Id,
            o.Status.ToString(),
            o.Total,
            o.Currency,
            o.Items.Sum(i => i.Quantity),
            o.CreatedAt
        ));
    }

    private static OrderDto ToDto(OrderEntity order) => new(
        order.Id,
        order.UserId,
        order.Status.ToString(),
        order.Total,
        order.Currency,
        order.PaymentId,
        order.Items.Select(i => new OrderItemDto(
            i.Id,
            i.Sku,
            i.Name,
            i.Quantity,
            i.UnitPrice,
            i.ImageUrl,
            i.Quantity * i.UnitPrice
        )),
        order.CreatedAt,
        order.UpdatedAt
    );
}
