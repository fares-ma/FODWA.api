using Domain.Models.Common;

namespace Domain.Models.Lookups;

/// <summary>
/// Skills lookup table
/// </summary>
public class Skill : BaseEntity
{
    /// <summary>
    /// Skill name in Arabic
    /// </summary>
    public string NameAr { get; set; } = string.Empty;
    
    /// <summary>
    /// Skill name in English
    /// </summary>
    public string NameEn { get; set; } = string.Empty;
    
    /// <summary>
    /// Skill description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Whether the skill is active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    #region Navigation Properties
    
    /// <summary>
    /// Users who have this skill
    /// </summary>
    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    
    #endregion
}
