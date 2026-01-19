namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO for user login
/// </summary>
public record LoginDto
{
    /// <summary>
    /// Email address or phone number
    /// </summary>
    public required string EmailOrPhone { get; init; }
    
    /// <summary>
    /// Password
    /// </summary>
    public required string Password { get; init; }
    
    /// <summary>
    /// Remember me flag
    /// </summary>
    public bool RememberMe { get; init; } = false;
}
