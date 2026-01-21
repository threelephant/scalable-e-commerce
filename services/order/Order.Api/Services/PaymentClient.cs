using Order.Api.Dtos;

namespace Order.Api.Services;

public interface IPaymentClient
{
    Task<AuthorizePaymentResponse?> AuthorizePaymentAsync(Guid orderId, decimal amount, string currency);
}

public class PaymentClient : IPaymentClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PaymentClient> _logger;

    public PaymentClient(HttpClient httpClient, ILogger<PaymentClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<AuthorizePaymentResponse?> AuthorizePaymentAsync(Guid orderId, decimal amount, string currency)
    {
        try
        {
            var request = new AuthorizePaymentRequest(orderId, amount, currency);
            
            var response = await _httpClient.PostAsJsonAsync("/authorize", request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Payment service returned {StatusCode} for order {OrderId}",
                    response.StatusCode, orderId);
                
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Payment error: {Error}", errorContent);
                
                return new AuthorizePaymentResponse(
                    Guid.Empty,
                    "Failed",
                    null,
                    $"Payment service returned {response.StatusCode}"
                );
            }

            return await response.Content.ReadFromJsonAsync<AuthorizePaymentResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authorizing payment for order {OrderId}", orderId);
            return new AuthorizePaymentResponse(
                Guid.Empty,
                "Failed",
                null,
                ex.Message
            );
        }
    }
}
