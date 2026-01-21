var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "catalog-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "Catalog Service",
    phase = "Phase 0 - Skeleton",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Service info",
        "GET /{id} - Get product by ID (Phase 1)",
        "GET /?query=&category=&page= - List products (Phase 1)"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

app.Run();
