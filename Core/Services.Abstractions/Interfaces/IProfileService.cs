using Services.Abstractions.DTOs.Profile;

namespace Services.Abstractions.Interfaces;

/// <summary>
/// Profile management service interface
/// </summary>
public interface IProfileService
{
    /// <summary>
    /// Get current user profile
    /// </summary>
    Task<ProfileDto> GetProfileAsync(string userId);
    
    /// <summary>
    /// Get individual user profile
    /// </summary>
    Task<IndividualProfileDto> GetIndividualProfileAsync(string userId);
    
    /// <summary>
    /// Get company user profile
    /// </summary>
    Task<CompanyProfileDto> GetCompanyProfileAsync(string userId);
    
    /// <summary>
    /// Update individual profile
    /// </summary>
    Task<IndividualProfileDto> UpdateIndividualProfileAsync(string userId, UpdateIndividualProfileDto dto);
    
    /// <summary>
    /// Update company profile
    /// </summary>
    Task<CompanyProfileDto> UpdateCompanyProfileAsync(string userId, UpdateCompanyProfileDto dto);
    
    /// <summary>
    /// Update profile image URL
    /// </summary>
    Task UpdateProfileImageAsync(string userId, string imageUrl);
    
    /// <summary>
    /// Update banner image URL
    /// </summary>
    Task UpdateBannerImageAsync(string userId, string imageUrl);
    
    /// <summary>
    /// Remove profile image
    /// </summary>
    Task RemoveProfileImageAsync(string userId);
    
    /// <summary>
    /// Remove banner image
    /// </summary>
    Task RemoveBannerImageAsync(string userId);
    
    /// <summary>
    /// Change user password
    /// </summary>
    Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    
    /// <summary>
    /// Add skills to individual user
    /// </summary>
    Task AddSkillsAsync(string userId, List<Guid> skillIds);
    
    /// <summary>
    /// Remove skill from individual user
    /// </summary>
    Task RemoveSkillAsync(string userId, Guid skillId);
    
    /// <summary>
    /// Add services to company user
    /// </summary>
    Task AddServicesAsync(string userId, List<Guid> serviceIds);
    
    /// <summary>
    /// Remove service from company user
    /// </summary>
    Task RemoveServiceAsync(string userId, Guid serviceId);
}
