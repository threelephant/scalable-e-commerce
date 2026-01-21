using Cart.Api.Endpoints;
using Cart.Api.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

// Configure Redis with retry on connect
var redisConnection = builder.Configuration["Redis:Connection"] ?? "localhost:6379";
var redisOptions = ConfigurationOptions.Parse(redisConnection);
redisOptions.AbortOnConnectFail = false; // Allow retry if Redis not immediately available
redisOptions.ConnectRetry = 5;
redisOptions.ConnectTimeout = 5000;

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(redisOptions));

// Add Cart Service
builder.Services.AddScoped<ICartService, CartService>();

// Add Catalog Client with HttpClient
var catalogServiceUrl = builder.Configuration["Services:Catalog"] ?? "http://catalog-service:5002";
builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(client =>
{
    client.BaseAddress = new Uri(catalogServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "cart-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "Cart Service",
    phase = "Phase 2 - Cart",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Get cart contents",
        "POST /items - Add item to cart",
        "PATCH /items/{sku} - Update item quantity",
        "DELETE /items/{sku} - Remove item from cart",
        "DELETE / - Clear cart"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

// Map cart endpoints
app.MapCartEndpoints();

app.Run();
