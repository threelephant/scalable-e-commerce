using Microsoft.EntityFrameworkCore;
using Order.Api.Data;
using Order.Api.Endpoints;
using Order.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

// Configure database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=orderdb;Username=postgres;Password=postgres";
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add Order Service
builder.Services.AddScoped<IOrderService, OrderService>();

// Add Cart Client with HttpClient
var cartServiceUrl = builder.Configuration["Services:Cart"] ?? "http://cart-service:5004";
builder.Services.AddHttpClient<ICartClient, CartClient>(client =>
{
    client.BaseAddress = new Uri(cartServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Add Payment Client with HttpClient
var paymentServiceUrl = builder.Configuration["Services:Payment"] ?? "http://payment-service:5006";
builder.Services.AddHttpClient<IPaymentClient, PaymentClient>(client =>
{
    client.BaseAddress = new Uri(paymentServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await db.Database.EnsureCreatedAsync();
}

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
app.MapGet("/info", () => new
{
    service = "Order Service",
    phase = "Phase 3 - Orders (Sync)",
    endpoints = new[]
    {
        "GET /health - Health check",
        "POST /checkout - Create order from cart",
        "GET / - Get order history",
        "GET /{id} - Get order by ID"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

// Map order endpoints
app.MapOrderEndpoints();

app.Run();
