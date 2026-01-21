using Order.Api.Dtos;

namespace Order.Api.Services;

public interface ICartClient
{
    Task<CartDto?> GetCartAsync(Guid userId);
    Task<bool> ClearCartAsync(Guid userId);
}

public class CartClient : ICartClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CartClient> _logger;

    public CartClient(HttpClient httpClient, ILogger<CartClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<CartDto?> GetCartAsync(Guid userId)
    {
        try
        {
            // Call cart service with user ID header (mimicking gateway behavior)
            var request = new HttpRequestMessage(HttpMethod.Get, "/cart");
            request.Headers.Add("X-User-Id", userId.ToString());

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Cart service returned {StatusCode} for user {UserId}",
                    response.StatusCode, userId);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<CartDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching cart for user {UserId}", userId);
            return null;
        }
    }

    public async Task<bool> ClearCartAsync(Guid userId)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, "/cart");
            request.Headers.Add("X-User-Id", userId.ToString());

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to clear cart for user {UserId}: {StatusCode}",
                    userId, response.StatusCode);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cart for user {UserId}", userId);
            return false;
        }
    }
}
