using Microsoft.AspNetCore.Http;
using Services.Abstractions.DTOs.Files;

namespace Services.Abstractions.Interfaces;

/// <summary>
/// File upload service interface
/// </summary>
public interface IFileService
{
    /// <summary>
    /// Upload a profile image
    /// </summary>
    /// <param name="file">Image file</param>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with file URL</returns>
    Task<FileUploadResponseDto> UploadProfileImageAsync(
        IFormFile file, 
        string userId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Upload a banner image
    /// </summary>
    /// <param name="file">Image file</param>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with file URL</returns>
    Task<FileUploadResponseDto> UploadBannerImageAsync(
        IFormFile file, 
        string userId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Upload a general file
    /// </summary>
    /// <param name="file">File to upload</param>
    /// <param name="folder">Target folder</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with file URL</returns>
    Task<FileUploadResponseDto> UploadFileAsync(
        IFormFile file, 
        string folder, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Delete a file
    /// </summary>
    /// <param name="fileUrl">File URL to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<bool> DeleteFileAsync(
        string fileUrl, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update user profile image URL in database
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="imageUrl">New image URL</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<bool> UpdateProfileImageUrlAsync(
        string userId, 
        string imageUrl, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update user banner image URL in database
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="imageUrl">New image URL</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<bool> UpdateBannerImageUrlAsync(
        string userId, 
        string imageUrl, 
        CancellationToken cancellationToken = default);
}
