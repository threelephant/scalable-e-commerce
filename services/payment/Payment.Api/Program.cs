using Microsoft.EntityFrameworkCore;
using Payment.Api.Data;
using Payment.Api.Endpoints;
using Payment.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

// Configure database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=paymentdb;Username=postgres;Password=postgres";
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add Payment Service
builder.Services.AddScoped<IPaymentService, PaymentService>();

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    await db.Database.EnsureCreatedAsync();
}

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
    phase = "Phase 3 - Orders (Stub)",
    endpoints = new[]
    {
        "GET /health - Health check",
        "POST /authorize - Authorize payment (stub)",
        "GET /{id} - Get payment by ID",
        "GET /order/{orderId} - Get payment by order ID"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

// Map payment endpoints
app.MapPaymentEndpoints();

app.Run();
