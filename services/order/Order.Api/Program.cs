var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "order-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "Order Service",
    phase = "Phase 0 - Skeleton",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Service info",
        "GET /{id} - Get order by ID (Phase 3)",
        "GET /history - Get order history (Phase 3)",
        "POST /checkout - Create order from cart (Phase 3)"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

app.Run();
