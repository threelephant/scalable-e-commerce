using System.ComponentModel.DataAnnotations;

namespace User.Api.Dtos;

public record RegisterRequest(
    [Required][EmailAddress] string Email,
    [Required][MinLength(8)] string Password,
    string? FirstName,
    string? LastName
);

public record LoginRequest(
    [Required][EmailAddress] string Email,
    [Required] string Password
);

public record RefreshRequest(
    [Required] string RefreshToken
);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    UserDto User
);

public record UserDto(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    string? Phone,
    DateTime CreatedAt
);

public record UpdateProfileRequest(
    string? FirstName,
    string? LastName,
    string? Phone
);
