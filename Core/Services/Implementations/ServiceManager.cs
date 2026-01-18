using Services.Abstractions.Interfaces;

namespace Services.Implementations;

/// <summary>
/// مدير الخدمات - نقطة الوصول الموحدة
/// </summary>
public class ServiceManager : IServiceManager
{
    private readonly Lazy<IAuthService> _authService;

    public ServiceManager(Lazy<IAuthService> authService)
    {
        _authService = authService;
    }

    /// <inheritdoc />
    public IAuthService AuthService => _authService.Value;
}
