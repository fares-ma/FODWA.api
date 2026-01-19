using Domain.Enums;

namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO for authentication response
/// </summary>
public record AuthResponseDto
{
    /// <summary>
    /// Whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// Result message
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// JWT Access Token
    /// </summary>
    public string? AccessToken { get; init; }
    
    /// <summary>
    /// Refresh Token
    /// </summary>
    public string? RefreshToken { get; init; }
    
    /// <summary>
    /// Token expiry date
    /// </summary>
    public DateTime? ExpiresAt { get; init; }
    
    /// <summary>
    /// User information
    /// </summary>
    public UserInfoDto? User { get; init; }
}

/// <summary>
/// DTO for basic user information
/// </summary>
public record UserInfoDto
{
    /// <summary>
    /// User ID
    /// </summary>
    public string Id { get; init; } = string.Empty;
    
    /// <summary>
    /// Full name
    /// </summary>
    public string FullName { get; init; } = string.Empty;
    
    /// <summary>
    /// Email address
    /// </summary>
    public string Email { get; init; } = string.Empty;
    
    /// <summary>
    /// Phone number
    /// </summary>
    public string? PhoneNumber { get; init; }
    
    /// <summary>
    /// Profile image URL
    /// </summary>
    public string? ProfileImageUrl { get; init; }
    
    /// <summary>
    /// Account type
    /// </summary>
    public UserType UserType { get; init; }
    
    /// <summary>
    /// Whether the account is verified
    /// </summary>
    public bool IsVerified { get; init; }
    
    /// <summary>
    /// User roles
    /// </summary>
    public List<string> Roles { get; init; } = new();
}
