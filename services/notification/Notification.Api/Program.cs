var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "notification-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "Notification Service",
    phase = "Phase 0 - Skeleton",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET / - Service info",
        "Events consumed (Phase 4):",
        "  - OrderConfirmed → Send confirmation email",
        "  - PaymentFailed → Send failure notification",
        "  - ShipmentUpdated → Send tracking update"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

app.Run();
