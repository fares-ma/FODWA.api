using Domain.Models.Identity;

namespace Domain.Models.Lookups;

/// <summary>
/// Junction table between users and skills (Many-to-Many)
/// </summary>
public class UserSkill
{
    /// <summary>
    /// User ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// User navigation property
    /// </summary>
    public virtual IndividualUser User { get; set; } = null!;
    
    /// <summary>
    /// Skill ID
    /// </summary>
    public Guid SkillId { get; set; }
    
    /// <summary>
    /// Skill navigation property
    /// </summary>
    public virtual Skill Skill { get; set; } = null!;
    
    /// <summary>
    /// Proficiency level (1-5)
    /// </summary>
    public int? ProficiencyLevel { get; set; }
    
    /// <summary>
    /// Years of experience
    /// </summary>
    public int? YearsOfExperience { get; set; }
    
    /// <summary>
    /// Date added
    /// </summary>
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
