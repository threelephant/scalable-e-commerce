using Catalog.Api.Data;
using Catalog.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

// Add DbContext
builder.Services.AddDbContext<CatalogDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

// Apply database schema and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    
    // Ensure database schema is created
    await db.Database.EnsureCreatedAsync();
    
    // Seed data if empty
    await SeedData.InitializeAsync(db);
}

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
    phase = "Phase 1 - Read-only Shopping",
    endpoints = new[]
    {
        "GET /health - Health check",
        "GET /products - List products (paginated, filterable)",
        "GET /products/{id} - Get product details",
        "GET /categories - List all categories",
        "GET /categories/tree - Get category hierarchy",
        "GET /categories/{id} - Get category details",
        "GET /categories/{id}/products - Products in category"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

// Map endpoints under /products and /categories paths
app.MapProductEndpoints();
app.MapCategoryEndpoints();

app.Run();
