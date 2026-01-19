using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstractions.DTOs.Profile;
using Services.Abstractions.Interfaces;
using System.Security.Claims;

namespace FODWA.api.Controllers;

/// <summary>
/// Profile management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) 
        ?? throw new UnauthorizedAccessException("المستخدم غير مسجل الدخول");

    /// <summary>
    /// Get current user profile
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> GetProfile()
    {
        try
        {
            var profile = await _profileService.GetProfileAsync(GetUserId());
            return Ok(profile);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get individual profile details
    /// </summary>
    [HttpGet("individual")]
    public async Task<ActionResult<IndividualProfileDto>> GetIndividualProfile()
    {
        try
        {
            var profile = await _profileService.GetIndividualProfileAsync(GetUserId());
            return Ok(profile);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get company profile details
    /// </summary>
    [HttpGet("company")]
    public async Task<ActionResult<CompanyProfileDto>> GetCompanyProfile()
    {
        try
        {
            var profile = await _profileService.GetCompanyProfileAsync(GetUserId());
            return Ok(profile);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update individual profile
    /// </summary>
    [HttpPut("individual")]
    public async Task<ActionResult<IndividualProfileDto>> UpdateIndividualProfile([FromBody] UpdateIndividualProfileDto dto)
    {
        try
        {
            var profile = await _profileService.UpdateIndividualProfileAsync(GetUserId(), dto);
            return Ok(profile);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update company profile
    /// </summary>
    [HttpPut("company")]
    public async Task<ActionResult<CompanyProfileDto>> UpdateCompanyProfile([FromBody] UpdateCompanyProfileDto dto)
    {
        try
        {
            var profile = await _profileService.UpdateCompanyProfileAsync(GetUserId(), dto);
            return Ok(profile);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Change password
    /// </summary>
    [HttpPost("change-password")]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        try
        {
            await _profileService.ChangePasswordAsync(GetUserId(), dto);
            return Ok(new { message = "تم تغيير كلمة المرور بنجاح" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Add skills to individual profile
    /// </summary>
    [HttpPost("skills")]
    public async Task<ActionResult> AddSkills([FromBody] List<Guid> skillIds)
    {
        try
        {
            await _profileService.AddSkillsAsync(GetUserId(), skillIds);
            return Ok(new { message = "تم إضافة المهارات بنجاح" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Remove skill from individual profile
    /// </summary>
    [HttpDelete("skills/{skillId}")]
    public async Task<ActionResult> RemoveSkill(Guid skillId)
    {
        try
        {
            await _profileService.RemoveSkillAsync(GetUserId(), skillId);
            return Ok(new { message = "تم حذف المهارة بنجاح" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Add services to company profile
    /// </summary>
    [HttpPost("services")]
    public async Task<ActionResult> AddServices([FromBody] List<Guid> serviceIds)
    {
        try
        {
            await _profileService.AddServicesAsync(GetUserId(), serviceIds);
            return Ok(new { message = "تم إضافة الخدمات بنجاح" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Remove service from company profile
    /// </summary>
    [HttpDelete("services/{serviceId}")]
    public async Task<ActionResult> RemoveService(Guid serviceId)
    {
        try
        {
            await _profileService.RemoveServiceAsync(GetUserId(), serviceId);
            return Ok(new { message = "تم حذف الخدمة بنجاح" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
