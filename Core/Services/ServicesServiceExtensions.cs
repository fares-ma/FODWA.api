using Domain.Models.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Services.Abstractions.Interfaces;
using Services.Configuration;
using Services.Helpers;
using Services.Implementations;
using Services.Validators.Auth;
using System.Text;

namespace Services;

/// <summary>
/// امتداد لتسجيل خدمات Services
/// </summary>
public static class ServicesServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // تسجيل إعدادات JWT
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        
        // تسجيل JWT Helper
        services.AddScoped<JwtTokenHelper>();
        
        // تسجيل Validators
        services.AddValidatorsFromAssemblyContaining<RegisterIndividualValidator>();
        
        // تسجيل الخدمات
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<Lazy<IAuthService>>(provider => 
            new Lazy<IAuthService>(() => provider.GetRequiredService<IAuthService>()));
        
        services.AddScoped<IServiceManager, ServiceManager>();
        
        return services;
    }
}
