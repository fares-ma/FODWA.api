namespace Services.Abstractions.Interfaces;

/// <summary>
/// Service manager interface - Unified access point for all services
/// </summary>
public interface IServiceManager
{
    /// <summary>
    /// Authentication service
    /// </summary>
    IAuthService AuthService { get; }
}
