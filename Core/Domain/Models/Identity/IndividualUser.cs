using Domain.Enums;
using Domain.Models.Lookups;

namespace Domain.Models.Identity;

/// <summary>
/// Individual/Personal user
/// Contains properties specific to individuals such as gender, date of birth, and skills
/// </summary>
public class IndividualUser : ApplicationUser
{
    public IndividualUser()
    {
        UserType = UserType.Individual;
    }

    #region Personal Details
    
    /// <summary>
    /// Gender
    /// </summary>
    public Gender? Gender { get; set; }
    
    /// <summary>
    /// Date of birth
    /// </summary>
    public DateOnly? DateOfBirth { get; set; }
    
    /// <summary>
    /// Age (calculated)
    /// </summary>
    public int? Age => DateOfBirth.HasValue 
        ? DateTime.Today.Year - DateOfBirth.Value.Year - 
          (DateTime.Today.DayOfYear < DateOfBirth.Value.DayOfYear ? 1 : 0)
        : null;
    
    #endregion

    #region Professional Information
    
    /// <summary>
    /// General job title
    /// </summary>
    public string? GeneralJob { get; set; }
    
    /// <summary>
    /// Specialization
    /// </summary>
    public string? Specialization { get; set; }
    
    #endregion

    #region Navigation Properties
    
    /// <summary>
    /// User skills
    /// </summary>
    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    
    #endregion
}
