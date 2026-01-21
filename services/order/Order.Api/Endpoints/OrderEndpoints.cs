using Order.Api.Services;

namespace Order.Api.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("").WithTags("Orders");

        // POST /checkout - Create order from cart
        group.MapPost("/checkout", async (HttpContext context, IOrderService orderService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var result = await orderService.CheckoutAsync(userId.Value);

            if (result.OrderId == Guid.Empty)
            {
                return Results.BadRequest(new { error = result.Message });
            }

            if (result.Status == "PaymentFailed")
            {
                return Results.UnprocessableEntity(new
                {
                    orderId = result.OrderId,
                    status = result.Status,
                    error = result.Message
                });
            }

            return Results.Created($"/{result.OrderId}", result);
        })
        .WithName("Checkout")
        .WithDescription("Create an order from the current cart");

        // GET / - Get order history
        group.MapGet("/", async (HttpContext context, IOrderService orderService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var orders = await orderService.GetOrderHistoryAsync(userId.Value);
            return Results.Ok(new { orders });
        })
        .WithName("GetOrderHistory")
        .WithDescription("Get all orders for the current user");

        // GET /{id} - Get order by ID
        group.MapGet("/{id:guid}", async (Guid id, HttpContext context, IOrderService orderService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var order = await orderService.GetByIdAsync(id, userId.Value);
            return order == null
                ? Results.NotFound(new { error = "Order not found" })
                : Results.Ok(order);
        })
        .WithName("GetOrderById")
        .WithDescription("Get order details by ID");
    }

    private static Guid? GetUserId(HttpContext context)
    {
        // Get user ID from header (set by gateway after ForwardAuth)
        var userIdHeader = context.Request.Headers["X-User-Id"].FirstOrDefault();
        if (!string.IsNullOrEmpty(userIdHeader) && Guid.TryParse(userIdHeader, out var userId))
        {
            return userId;
        }

        return null;
    }
}
