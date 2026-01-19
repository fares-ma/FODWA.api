using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstractions.DTOs.Files;
using Services.Abstractions.Interfaces;
using System.Security.Claims;

namespace FODWA.api.Controllers;

/// <summary>
/// File Upload Controller - Handles profile and banner image uploads
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileService _fileService;
    private readonly ILogger<FilesController> _logger;

    public FilesController(
        IFileService fileService,
        ILogger<FilesController> logger)
    {
        _fileService = fileService;
        _logger = logger;
    }

    /// <summary>
    /// Upload profile image
    /// </summary>
    /// <param name="file">Image file (max 5MB, jpg/png/gif/webp)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with file URL</returns>
    [HttpPost("profile-image")]
    [ProducesResponseType(typeof(FileUploadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileUploadResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadProfileImage(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _fileService.UploadProfileImageAsync(file, userId, cancellationToken);
        
        if (!result.IsSuccess)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Upload banner image
    /// </summary>
    /// <param name="file">Image file (max 10MB, recommended 3200x410 pixels)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with file URL</returns>
    [HttpPost("banner-image")]
    [ProducesResponseType(typeof(FileUploadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileUploadResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadBannerImage(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _fileService.UploadBannerImageAsync(file, userId, cancellationToken);
        
        if (!result.IsSuccess)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Delete profile image
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("profile-image")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteProfileImage(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _fileService.UpdateProfileImageUrlAsync(userId, string.Empty, cancellationToken);
        
        return Ok(new { IsSuccess = result, Message = result ? "Profile image deleted" : "Failed to delete profile image" });
    }

    /// <summary>
    /// Delete banner image
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("banner-image")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteBannerImage(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _fileService.UpdateBannerImageUrlAsync(userId, string.Empty, cancellationToken);
        
        return Ok(new { IsSuccess = result, Message = result ? "Banner image deleted" : "Failed to delete banner image" });
    }

    /// <summary>
    /// Upload image for registration (no authentication required)
    /// Temporary image storage - will be associated with user after registration
    /// </summary>
    /// <param name="file">Image file (max 5MB, jpg/png/gif/webp)</param>
    /// <param name="type">Image type: profile or banner</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with file URL</returns>
    [HttpPost("upload-temp")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FileUploadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileUploadResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadTempImage(
        IFormFile file,
        [FromQuery] string type,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new FileUploadResponseDto 
            { 
                IsSuccess = false, 
                Message = "No file provided" 
            });

        var folder = type?.ToLower() switch
        {
            "profile" => "profiles",
            "banner" => "banners",
            _ => "temp"
        };

        var result = await _fileService.UploadFileAsync(file, folder, cancellationToken);
        
        if (!result.IsSuccess)
            return BadRequest(result);
        
        return Ok(result);
    }
}
