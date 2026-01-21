using System.Text.Json;
using Cart.Api.Dtos;
using Cart.Api.Models;
using StackExchange.Redis;

namespace Cart.Api.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId);
    Task<CartItem?> AddItemAsync(Guid userId, string sku, int quantity, ProductDto product);
    Task<CartItem?> UpdateItemAsync(Guid userId, string sku, int quantity);
    Task<bool> RemoveItemAsync(Guid userId, string sku);
    Task<bool> ClearCartAsync(Guid userId);
}

public class CartService : ICartService
{
    private readonly IDatabase _redis;
    private readonly TimeSpan _cartExpiry = TimeSpan.FromDays(7);
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public CartService(IConnectionMultiplexer redis)
    {
        _redis = redis.GetDatabase();
    }

    private static string GetCartKey(Guid userId) => $"cart:{userId}";

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var key = GetCartKey(userId);
        var entries = await _redis.HashGetAllAsync(key);

        var items = entries
            .Select(e => JsonSerializer.Deserialize<CartItem>(e.Value!, _jsonOptions)!)
            .Where(item => item != null)
            .Select(item => new CartItemDto(
                item.Sku,
                item.Name,
                item.Price,
                item.Quantity,
                item.ImageUrl,
                item.Price * item.Quantity
            ))
            .ToList();

        // Refresh expiry on access
        if (entries.Length > 0)
        {
            await _redis.KeyExpireAsync(key, _cartExpiry);
        }

        return new CartDto(
            userId,
            items,
            items.Sum(i => i.Quantity),
            items.Sum(i => i.Subtotal)
        );
    }

    public async Task<CartItem?> AddItemAsync(Guid userId, string sku, int quantity, ProductDto product)
    {
        var key = GetCartKey(userId);
        
        // Check if item already exists
        var existingJson = await _redis.HashGetAsync(key, sku);
        CartItem item;

        if (existingJson.HasValue)
        {
            // Update existing item quantity
            item = JsonSerializer.Deserialize<CartItem>(existingJson!, _jsonOptions)!;
            item.Quantity += quantity;
            item.Price = product.Price; // Update to current price
            item.Name = product.Name;
            item.ImageUrl = product.ImageUrl;
        }
        else
        {
            // Create new cart item
            item = new CartItem
            {
                Sku = sku,
                Name = product.Name,
                Price = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl,
                AddedAt = DateTime.UtcNow
            };
        }

        var json = JsonSerializer.Serialize(item, _jsonOptions);
        await _redis.HashSetAsync(key, sku, json);
        await _redis.KeyExpireAsync(key, _cartExpiry);

        return item;
    }

    public async Task<CartItem?> UpdateItemAsync(Guid userId, string sku, int quantity)
    {
        var key = GetCartKey(userId);
        var existingJson = await _redis.HashGetAsync(key, sku);

        if (!existingJson.HasValue)
        {
            return null;
        }

        var item = JsonSerializer.Deserialize<CartItem>(existingJson!, _jsonOptions)!;
        item.Quantity = quantity;

        var json = JsonSerializer.Serialize(item, _jsonOptions);
        await _redis.HashSetAsync(key, sku, json);
        await _redis.KeyExpireAsync(key, _cartExpiry);

        return item;
    }

    public async Task<bool> RemoveItemAsync(Guid userId, string sku)
    {
        var key = GetCartKey(userId);
        return await _redis.HashDeleteAsync(key, sku);
    }

    public async Task<bool> ClearCartAsync(Guid userId)
    {
        var key = GetCartKey(userId);
        return await _redis.KeyDeleteAsync(key);
    }
}
