namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO لتجديد Token
/// </summary>
public record RefreshTokenDto
{
    /// <summary>
    /// Access Token الحالي
    /// </summary>
    public required string AccessToken { get; init; }
    
    /// <summary>
    /// Refresh Token
    /// </summary>
    public required string RefreshToken { get; init; }
}
