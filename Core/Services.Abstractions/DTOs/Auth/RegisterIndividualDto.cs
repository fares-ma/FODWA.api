using Domain.Enums;

namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO for individual user registration
/// </summary>
public record RegisterIndividualDto
{
    #region Required Fields
    
    /// <summary>
    /// Full name
    /// </summary>
    public required string FullName { get; init; }
    
    /// <summary>
    /// Email address
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// Phone number
    /// </summary>
    public required string PhoneNumber { get; init; }
    
    /// <summary>
    /// Password
    /// </summary>
    public required string Password { get; init; }
    
    /// <summary>
    /// Confirm password
    /// </summary>
    public required string ConfirmPassword { get; init; }
    
    /// <summary>
    /// Country
    /// </summary>
    public required string Country { get; init; }
    
    /// <summary>
    /// Accept terms and conditions
    /// </summary>
    public required bool AcceptTerms { get; init; }
    
    #endregion

    #region Optional Fields
    
    /// <summary>
    /// City
    /// </summary>
    public string? City { get; init; }
    
    /// <summary>
    /// Street
    /// </summary>
    public string? Street { get; init; }
    
    /// <summary>
    /// Building number
    /// </summary>
    public string? BuildingNumber { get; init; }
    
    /// <summary>
    /// Apartment number
    /// </summary>
    public string? ApartmentNumber { get; init; }
    
    /// <summary>
    /// Gender
    /// </summary>
    public Gender? Gender { get; init; }
    
    /// <summary>
    /// Date of birth
    /// </summary>
    public DateOnly? DateOfBirth { get; init; }
    
    /// <summary>
    /// General job title
    /// </summary>
    public string? GeneralJob { get; init; }
    
    /// <summary>
    /// Specialization
    /// </summary>
    public string? Specialization { get; init; }
    
    /// <summary>
    /// About me / Bio
    /// </summary>
    public string? AboutMe { get; init; }
    
    /// <summary>
    /// List of skill IDs
    /// </summary>
    public List<Guid>? SkillIds { get; init; }
    
    /// <summary>
    /// Profile image URL (uploaded separately then passed here)
    /// </summary>
    public string? ProfileImageUrl { get; init; }
    
    /// <summary>
    /// Banner image URL (uploaded separately then passed here)
    /// </summary>
    public string? BannerImageUrl { get; init; }
    
    #endregion
}
