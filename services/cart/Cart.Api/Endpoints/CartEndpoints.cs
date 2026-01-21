using Cart.Api.Dtos;
using Cart.Api.Services;

namespace Cart.Api.Endpoints;

public static class CartEndpoints
{
    public static void MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("").WithTags("Cart");

        // GET /cart - Get current user's cart
        group.MapGet("/cart", async (HttpContext context, ICartService cartService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var cart = await cartService.GetCartAsync(userId.Value);
            return Results.Ok(cart);
        })
        .WithName("GetCart")
        .WithDescription("Get current user's shopping cart");

        // POST /items - Add item to cart
        group.MapPost("/items", async (
            HttpContext context,
            AddCartItemRequest request,
            ICartService cartService,
            ICatalogClient catalogClient) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            // Validate product exists in catalog
            var product = await catalogClient.GetProductBySkuAsync(request.Sku);
            if (product == null)
            {
                return Results.NotFound(new { error = $"Product with SKU '{request.Sku}' not found" });
            }

            var item = await cartService.AddItemAsync(userId.Value, request.Sku, request.Quantity, product);
            
            return Results.Created($"/items/{item!.Sku}", new CartItemDto(
                item.Sku,
                item.Name,
                item.Price,
                item.Quantity,
                item.ImageUrl,
                item.Price * item.Quantity
            ));
        })
        .WithName("AddCartItem")
        .WithDescription("Add an item to the cart");

        // PATCH /items/{sku} - Update item quantity
        group.MapPatch("/items/{sku}", async (
            string sku,
            HttpContext context,
            UpdateCartItemRequest request,
            ICartService cartService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var item = await cartService.UpdateItemAsync(userId.Value, sku, request.Quantity);
            
            if (item == null)
            {
                return Results.NotFound(new { error = $"Item with SKU '{sku}' not found in cart" });
            }

            return Results.Ok(new CartItemDto(
                item.Sku,
                item.Name,
                item.Price,
                item.Quantity,
                item.ImageUrl,
                item.Price * item.Quantity
            ));
        })
        .WithName("UpdateCartItem")
        .WithDescription("Update quantity of an item in the cart");

        // DELETE /items/{sku} - Remove item from cart
        group.MapDelete("/items/{sku}", async (
            string sku,
            HttpContext context,
            ICartService cartService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var removed = await cartService.RemoveItemAsync(userId.Value, sku);
            
            if (!removed)
            {
                return Results.NotFound(new { error = $"Item with SKU '{sku}' not found in cart" });
            }

            return Results.NoContent();
        })
        .WithName("RemoveCartItem")
        .WithDescription("Remove an item from the cart");

        // DELETE /cart - Clear entire cart
        group.MapDelete("/cart", async (HttpContext context, ICartService cartService) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            await cartService.ClearCartAsync(userId.Value);
            return Results.NoContent();
        })
        .WithName("ClearCart")
        .WithDescription("Remove all items from the cart");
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
