namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO for company registration
/// </summary>
public record RegisterCompanyDto
{
    #region Required Fields
    
    /// <summary>
    /// Company name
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
    /// Business sector ID
    /// </summary>
    public Guid? BusinessSectorId { get; init; }
    
    /// <summary>
    /// Tax number
    /// </summary>
    public string? TaxNumber { get; init; }
    
    /// <summary>
    /// Commercial registration number
    /// </summary>
    public string? CommercialRegistrationNumber { get; init; }
    
    /// <summary>
    /// About the company
    /// </summary>
    public string? AboutMe { get; init; }
    
    /// <summary>
    /// List of service IDs
    /// </summary>
    public List<Guid>? ServiceIds { get; init; }
    
    /// <summary>
    /// Profile/Logo image URL (uploaded separately then passed here)
    /// </summary>
    public string? ProfileImageUrl { get; init; }
    
    /// <summary>
    /// Banner image URL (uploaded separately then passed here)
    /// </summary>
    public string? BannerImageUrl { get; init; }
    
    #endregion
}
