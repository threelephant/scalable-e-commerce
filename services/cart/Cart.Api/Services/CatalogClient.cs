using Cart.Api.Dtos;

namespace Cart.Api.Services;

public interface ICatalogClient
{
    Task<ProductDto?> GetProductBySkuAsync(string sku);
}

public class CatalogClient : ICatalogClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CatalogClient> _logger;

    public CatalogClient(HttpClient httpClient, ILogger<CatalogClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProductDto?> GetProductBySkuAsync(string sku)
    {
        try
        {
            // Get product directly by SKU endpoint
            var response = await _httpClient.GetAsync($"/products/sku/{Uri.EscapeDataString(sku)}");
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Product with SKU {Sku} not found in catalog", sku);
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Catalog service returned {StatusCode} for SKU {Sku}", 
                    response.StatusCode, sku);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching product with SKU {Sku} from catalog", sku);
            return null;
        }
    }
}
