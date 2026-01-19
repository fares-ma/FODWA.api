namespace Services.Abstractions.DTOs.Lookups;

/// <summary>
/// Base DTO for lookup items
/// </summary>
public record LookupDto
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; init; }
    
    /// <summary>
    /// Name in Arabic
    /// </summary>
    public string NameAr { get; init; } = string.Empty;
    
    /// <summary>
    /// Name in English
    /// </summary>
    public string NameEn { get; init; } = string.Empty;
    
    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; init; }
    
    /// <summary>
    /// Icon URL
    /// </summary>
    public string? IconUrl { get; init; }
    
    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; init; }
}

/// <summary>
/// DTO for skills
/// </summary>
public record SkillDto : LookupDto;

/// <summary>
/// DTO for services
/// </summary>
public record ServiceDto : LookupDto;

/// <summary>
/// DTO for business sectors
/// </summary>
public record SectorDto : LookupDto;

/// <summary>
/// DTO for countries
/// </summary>
public record CountryDto
{
    /// <summary>
    /// Country code (ISO 3166-1 alpha-2)
    /// </summary>
    public string Code { get; init; } = string.Empty;
    
    /// <summary>
    /// Country name in Arabic
    /// </summary>
    public string NameAr { get; init; } = string.Empty;
    
    /// <summary>
    /// Country name in English
    /// </summary>
    public string NameEn { get; init; } = string.Empty;
    
    /// <summary>
    /// Phone code (e.g., +966)
    /// </summary>
    public string PhoneCode { get; init; } = string.Empty;
    
    /// <summary>
    /// Flag emoji or URL
    /// </summary>
    public string? Flag { get; init; }
}

/// <summary>
/// DTO for cities
/// </summary>
public record CityDto
{
    /// <summary>
    /// City ID
    /// </summary>
    public int Id { get; init; }
    
    /// <summary>
    /// City name in Arabic
    /// </summary>
    public string NameAr { get; init; } = string.Empty;
    
    /// <summary>
    /// City name in English
    /// </summary>
    public string NameEn { get; init; } = string.Empty;
    
    /// <summary>
    /// Country code
    /// </summary>
    public string CountryCode { get; init; } = string.Empty;
}

/// <summary>
/// DTO for job titles
/// </summary>
public record JobDto
{
    /// <summary>
    /// Job ID
    /// </summary>
    public int Id { get; init; }
    
    /// <summary>
    /// Job name in Arabic
    /// </summary>
    public string NameAr { get; init; } = string.Empty;
    
    /// <summary>
    /// Job name in English
    /// </summary>
    public string NameEn { get; init; } = string.Empty;
}

/// <summary>
/// DTO for specializations
/// </summary>
public record SpecializationDto
{
    /// <summary>
    /// Specialization ID
    /// </summary>
    public int Id { get; init; }
    
    /// <summary>
    /// Specialization name in Arabic
    /// </summary>
    public string NameAr { get; init; } = string.Empty;
    
    /// <summary>
    /// Specialization name in English
    /// </summary>
    public string NameEn { get; init; } = string.Empty;
    
    /// <summary>
    /// Parent sector/category ID
    /// </summary>
    public Guid? SectorId { get; init; }
}
