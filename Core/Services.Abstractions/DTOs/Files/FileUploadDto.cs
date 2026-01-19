using Services.Abstractions.DTOs.Common;

namespace Services.Abstractions.DTOs.Files;

/// <summary>
/// DTO for file upload response
/// </summary>
public record FileUploadResponseDto
{
    /// <summary>
    /// Whether the upload was successful
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// Response message
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// File URL after upload
    /// </summary>
    public string? FileUrl { get; init; }
    
    /// <summary>
    /// Original file name
    /// </summary>
    public string? FileName { get; init; }
    
    /// <summary>
    /// File size in bytes
    /// </summary>
    public long? FileSize { get; init; }
}

/// <summary>
/// DTO for profile image update
/// </summary>
public record UpdateProfileImageDto
{
    /// <summary>
    /// Profile image URL
    /// </summary>
    public string? ProfileImageUrl { get; init; }
    
    /// <summary>
    /// Banner image URL
    /// </summary>
    public string? BannerImageUrl { get; init; }
}
