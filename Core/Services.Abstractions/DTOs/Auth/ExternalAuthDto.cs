namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO for external authentication (Google/Apple)
/// </summary>
public record ExternalAuthDto
{
    /// <summary>
    /// Provider name (Google/Apple)
    /// </summary>
    public required string Provider { get; init; }
    
    /// <summary>
    /// ID Token from the provider
    /// </summary>
    public required string IdToken { get; init; }
    
    /// <summary>
    /// Access Token from the provider (optional)
    /// </summary>
    public string? AccessToken { get; init; }
    
    /// <summary>
    /// User type for new registrations
    /// </summary>
    public string UserType { get; init; } = "Individual";
}

/// <summary>
/// External user info extracted from provider token
/// </summary>
public class ExternalUserInfo
{
    public string ProviderId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool EmailVerified { get; set; }
}
