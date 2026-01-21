var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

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
    phase = "Phase 0 - Skeleton",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Service info",
        "GET /items - Get cart items (Phase 2)",
        "POST /items - Add item to cart (Phase 2)",
        "PATCH /items/{sku} - Update item quantity (Phase 2)",
        "DELETE /items/{sku} - Remove item (Phase 2)"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

app.Run();
