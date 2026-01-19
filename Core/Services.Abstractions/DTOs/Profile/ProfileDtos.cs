namespace Services.Abstractions.DTOs.Profile;

using Services.Abstractions.DTOs.Lookups;

/// <summary>
/// Base profile response DTO
/// </summary>
public class ProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? BannerImageUrl { get; set; }
    public string? AboutMe { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string UserType { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Individual profile response DTO
/// </summary>
public class IndividualProfileDto : ProfileDto
{
    public string? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public int? Age { get; set; }
    public string? GeneralJob { get; set; }
    public string? Specialization { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
}

/// <summary>
/// Company profile response DTO
/// </summary>
public class CompanyProfileDto : ProfileDto
{
    public string? BusinessSectorId { get; set; }
    public string? BusinessSectorName { get; set; }
    public string? TaxNumber { get; set; }
    public string? CommercialRegistrationNumber { get; set; }
    public string? WebsiteUrl { get; set; }
    public List<ServiceDto> Services { get; set; } = new();
}

/// <summary>
/// Update base profile DTO
/// </summary>
public class UpdateProfileDto
{
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? AboutMe { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? BuildingNumber { get; set; }
    public string? ApartmentNumber { get; set; }
}

/// <summary>
/// Update individual profile DTO
/// </summary>
public class UpdateIndividualProfileDto : UpdateProfileDto
{
    public string? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? GeneralJob { get; set; }
    public string? Specialization { get; set; }
    public List<Guid>? SkillIds { get; set; }
}

/// <summary>
/// Update company profile DTO
/// </summary>
public class UpdateCompanyProfileDto : UpdateProfileDto
{
    public Guid? BusinessSectorId { get; set; }
    public string? TaxNumber { get; set; }
    public string? CommercialRegistrationNumber { get; set; }
    public string? WebsiteUrl { get; set; }
    public List<Guid>? ServiceIds { get; set; }
}

/// <summary>
/// Change password DTO
/// </summary>
public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
