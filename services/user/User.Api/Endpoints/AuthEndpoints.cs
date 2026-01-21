using User.Api.Dtos;
using User.Api.Services;

namespace User.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("").WithTags("Authentication");

        // POST /register - Register new user
        group.MapPost("/register", async (RegisterRequest request, IAuthService authService) =>
        {
            var (response, error) = await authService.RegisterAsync(request);
            
            if (error != null)
            {
                return Results.BadRequest(new { error });
            }

            return Results.Created($"/me", response);
        })
        .WithName("Register")
        .WithDescription("Register a new user account");

        // POST /login - Login user
        group.MapPost("/login", async (LoginRequest request, IAuthService authService) =>
        {
            var (response, error) = await authService.LoginAsync(request);
            
            if (error != null)
            {
                return Results.Unauthorized();
            }

            return Results.Ok(response);
        })
        .WithName("Login")
        .WithDescription("Authenticate user and return tokens");

        // POST /refresh - Refresh access token
        group.MapPost("/refresh", async (RefreshRequest request, IAuthService authService) =>
        {
            var (response, error) = await authService.RefreshAsync(request.RefreshToken);
            
            if (error != null)
            {
                return Results.Unauthorized();
            }

            return Results.Ok(response);
        })
        .WithName("RefreshToken")
        .WithDescription("Exchange refresh token for new access token");

        // POST /verify - Verify JWT token (for gateway ForwardAuth)
        group.MapGet("/verify", (HttpContext context, ITokenService tokenService) =>
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Results.Unauthorized();
            }

            var token = authHeader["Bearer ".Length..];
            var principal = tokenService.ValidateToken(token);

            if (principal == null)
            {
                return Results.Unauthorized();
            }

            var userId = principal.FindFirst("user_id")?.Value 
                ?? principal.FindFirst("sub")?.Value;
            var email = principal.FindFirst("email")?.Value;

            if (userId == null)
            {
                return Results.Unauthorized();
            }

            // Return headers for downstream services
            context.Response.Headers["X-User-Id"] = userId;
            context.Response.Headers["X-User-Email"] = email;

            return Results.Ok(new { userId, email });
        })
        .WithName("VerifyToken")
        .WithDescription("Verify JWT token (used by gateway ForwardAuth)");
    }
}
