using Microsoft.EntityFrameworkCore;
using User.Api.Data;
using User.Api.Dtos;

namespace User.Api.Endpoints;

public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/me").WithTags("Profile");

        // GET /me - Get current user profile
        group.MapGet("/", async (HttpContext context, UserDbContext db) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var user = await db.Users
                .Include(u => u.Profile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return Results.NotFound(new { error = "User not found" });
            }

            return Results.Ok(new UserDto(
                user.Id,
                user.Email,
                user.Profile?.FirstName,
                user.Profile?.LastName,
                user.Profile?.Phone,
                user.CreatedAt
            ));
        })
        .WithName("GetProfile")
        .WithDescription("Get current user profile");

        // PUT /me - Update current user profile
        group.MapPut("/", async (HttpContext context, UpdateProfileRequest request, UserDbContext db) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var user = await db.Users
                .Include(u => u.Profile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return Results.NotFound(new { error = "User not found" });
            }

            // Create profile if doesn't exist
            if (user.Profile == null)
            {
                user.Profile = new Models.Profile
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow
                };
                db.Profiles.Add(user.Profile);
            }

            // Update profile
            if (request.FirstName != null) user.Profile.FirstName = request.FirstName;
            if (request.LastName != null) user.Profile.LastName = request.LastName;
            if (request.Phone != null) user.Profile.Phone = request.Phone;
            user.Profile.UpdatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            return Results.Ok(new UserDto(
                user.Id,
                user.Email,
                user.Profile.FirstName,
                user.Profile.LastName,
                user.Profile.Phone,
                user.CreatedAt
            ));
        })
        .WithName("UpdateProfile")
        .WithDescription("Update current user profile");
    }

    private static Guid? GetUserId(HttpContext context)
    {
        // First try to get from header (set by gateway after ForwardAuth)
        var userIdHeader = context.Request.Headers["X-User-Id"].FirstOrDefault();
        if (!string.IsNullOrEmpty(userIdHeader) && Guid.TryParse(userIdHeader, out var headerUserId))
        {
            return headerUserId;
        }

        // Fallback to claims (if JWT auth is configured on the service itself)
        var userIdClaim = context.User.FindFirst("user_id")?.Value 
            ?? context.User.FindFirst("sub")?.Value;
        
        if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var claimUserId))
        {
            return claimUserId;
        }

        return null;
    }
}
