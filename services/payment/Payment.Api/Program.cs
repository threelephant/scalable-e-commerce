var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "payment-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "Payment Service",
    phase = "Phase 0 - Skeleton",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Service info",
        "POST /authorize - Authorize payment (Phase 4)",
        "POST /webhook/{provider} - Payment webhook (Phase 4)"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

app.Run();
