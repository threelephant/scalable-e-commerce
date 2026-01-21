using Microsoft.EntityFrameworkCore;
using User.Api.Data;
using User.Api.Endpoints;
using User.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

// Add DbContext
builder.Services.AddDbContext<UserDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connectionString);
});

// Add services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// Apply database schema on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    await db.Database.EnsureCreatedAsync();
}

// Health check endpoint
app.MapGet("/health", () => new
{
    service = "user-service",
    status = "healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
})
.WithName("HealthCheck")
.WithTags("Health");

// Root endpoint
app.MapGet("/", () => new
{
    service = "User Service",
    phase = "Phase 1 - Read-only Shopping",
    endpoints = new[]
    {
        "GET /health - Health check",
        "POST /register - Register new user",
        "POST /login - Login user",
        "POST /refresh - Refresh access token",
        "GET /verify - Verify JWT token (gateway)",
        "GET /me - Get current user profile",
        "PUT /me - Update current user profile"
    }
})
.WithName("ServiceInfo")
.WithTags("Info");

// Map endpoints
app.MapAuthEndpoints();
app.MapProfileEndpoints();

app.Run();
