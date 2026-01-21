var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "inventory-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "Inventory Service",
    phase = "Phase 0 - Skeleton",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Service info",
        "GET /{sku} - Get stock by SKU (Phase 4)",
        "POST /reserve - Reserve stock (Phase 4)",
        "POST /release - Release reservation (Phase 4)"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

app.Run();
