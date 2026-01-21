using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using User.Api.Data;
using User.Api.Dtos;
using User.Api.Models;

namespace User.Api.Services;

public interface IAuthService
{
    Task<(AuthResponse? Response, string? Error)> RegisterAsync(RegisterRequest request);
    Task<(AuthResponse? Response, string? Error)> LoginAsync(LoginRequest request);
    Task<(AuthResponse? Response, string? Error)> RefreshAsync(string refreshToken);
    Task<bool> RevokeRefreshTokenAsync(Guid userId, string refreshToken);
}

public class AuthService : IAuthService
{
    private readonly UserDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthService(UserDbContext context, ITokenService tokenService, IConfiguration configuration)
    {
        _context = context;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    public async Task<(AuthResponse? Response, string? Error)> RegisterAsync(RegisterRequest request)
    {
        // Check if email already exists
        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower()))
        {
            return (null, "Email already registered");
        }

        // Create user
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Email = request.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Create profile
        var profile = new Profile
        {
            UserId = user.Id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        user.Profile = profile;

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        var expiryMinutes = int.Parse(_configuration["JWT_ACCESS_EXPIRY_MINUTES"] 
            ?? _configuration["Jwt:AccessExpiryMinutes"] ?? "15");

        return (new AuthResponse(
            accessToken,
            refreshToken,
            expiryMinutes * 60,
            MapToUserDto(user)
        ), null);
    }

    public async Task<(AuthResponse? Response, string? Error)> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return (null, "Invalid email or password");
        }

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        var expiryMinutes = int.Parse(_configuration["JWT_ACCESS_EXPIRY_MINUTES"] 
            ?? _configuration["Jwt:AccessExpiryMinutes"] ?? "15");

        return (new AuthResponse(
            accessToken,
            refreshToken,
            expiryMinutes * 60,
            MapToUserDto(user)
        ), null);
    }

    public async Task<(AuthResponse? Response, string? Error)> RefreshAsync(string refreshToken)
    {
        var tokenHash = HashToken(refreshToken);
        
        var storedToken = await _context.RefreshTokens
            .Include(r => r.User)
            .ThenInclude(u => u.Profile)
            .FirstOrDefaultAsync(r => r.TokenHash == tokenHash);

        if (storedToken == null)
        {
            return (null, "Invalid refresh token");
        }

        if (!storedToken.IsActive)
        {
            return (null, "Refresh token expired or revoked");
        }

        // Revoke the used refresh token
        storedToken.RevokedAt = DateTime.UtcNow;

        // Generate new tokens
        var newAccessToken = _tokenService.GenerateAccessToken(storedToken.User);
        var newRefreshToken = await CreateRefreshTokenAsync(storedToken.UserId);

        await _context.SaveChangesAsync();

        var expiryMinutes = int.Parse(_configuration["JWT_ACCESS_EXPIRY_MINUTES"] 
            ?? _configuration["Jwt:AccessExpiryMinutes"] ?? "15");

        return (new AuthResponse(
            newAccessToken,
            newRefreshToken,
            expiryMinutes * 60,
            MapToUserDto(storedToken.User)
        ), null);
    }

    public async Task<bool> RevokeRefreshTokenAsync(Guid userId, string refreshToken)
    {
        var tokenHash = HashToken(refreshToken);
        
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.UserId == userId && r.TokenHash == tokenHash);

        if (storedToken == null || !storedToken.IsActive)
        {
            return false;
        }

        storedToken.RevokedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        
        return true;
    }

    private async Task<string> CreateRefreshTokenAsync(Guid userId)
    {
        var refreshToken = _tokenService.GenerateRefreshToken();
        var tokenHash = HashToken(refreshToken);
        
        var refreshDays = int.Parse(_configuration["JWT_REFRESH_EXPIRY_DAYS"] 
            ?? _configuration["Jwt:RefreshExpiryDays"] ?? "7");

        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = DateTime.UtcNow.AddDays(refreshDays),
            CreatedAt = DateTime.UtcNow
        };

        await _context.RefreshTokens.AddAsync(token);
        await _context.SaveChangesAsync();

        return refreshToken;
    }

    private static string HashToken(string token)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }

    private static UserDto MapToUserDto(UserEntity user)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.Profile?.FirstName,
            user.Profile?.LastName,
            user.Profile?.Phone,
            user.CreatedAt
        );
    }
}
