using Domain.Enums;
using Domain.Models.Common;
using Microsoft.AspNetCore.Identity;

namespace Domain.Models.Identity;

/// <summary>
/// Base application user - Parent entity for all user types
/// Uses Table-per-Hierarchy (TPH) inheritance
/// </summary>
public class ApplicationUser : IdentityUser, IAuditableEntity
{
    #region Personal Information
    
    /// <summary>
    /// Full name
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Profile image URL
    /// </summary>
    public string? ProfileImageUrl { get; set; }
    
    /// <summary>
    /// Banner/Cover image URL
    /// </summary>
    public string? BannerImageUrl { get; set; }
    
    /// <summary>
    /// About me / Bio
    /// </summary>
    public string? AboutMe { get; set; }
    
    #endregion

    #region Address Information
    
    /// <summary>
    /// Country
    /// </summary>
    public string? Country { get; set; }
    
    /// <summary>
    /// City
    /// </summary>
    public string? City { get; set; }
    
    /// <summary>
    /// Street
    /// </summary>
    public string? Street { get; set; }
    
    /// <summary>
    /// Building number
    /// </summary>
    public string? BuildingNumber { get; set; }
    
    /// <summary>
    /// Apartment number
    /// </summary>
    public string? ApartmentNumber { get; set; }
    
    #endregion

    #region Account Information
    
    /// <summary>
    /// Account type (Individual/Company)
    /// </summary>
    public UserType UserType { get; set; }
    
    /// <summary>
    /// Whether the account is active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Whether the account is verified
    /// </summary>
    public bool IsVerified { get; set; } = false;
    
    /// <summary>
    /// Last login date
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
    
    /// <summary>
    /// Refresh token for JWT renewal
    /// </summary>
    public string? RefreshToken { get; set; }
    
    /// <summary>
    /// Refresh token expiry date
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; set; }
    
    #endregion

    #region Terms & Conditions
    
    /// <summary>
    /// Whether terms and conditions were accepted
    /// </summary>
    public bool AcceptedTerms { get; set; } = false;
    
    /// <summary>
    /// Terms acceptance date
    /// </summary>
    public DateTime? TermsAcceptedAt { get; set; }
    
    #endregion

    #region Audit Fields
    
    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Created by user ID
    /// </summary>
    public string? CreatedBy { get; set; }
    
    /// <summary>
    /// Last update date
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// Updated by user ID
    /// </summary>
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    /// <summary>
    /// Deletion date
    /// </summary>
    public DateTime? DeletedAt { get; set; }
    
    #endregion
}
