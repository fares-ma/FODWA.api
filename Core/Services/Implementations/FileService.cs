using Domain.Models.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Services.Abstractions.DTOs.Files;
using Services.Abstractions.Interfaces;

namespace Services.Implementations;

/// <summary>
/// Implementation of file upload service
/// </summary>
public class FileService : IFileService
{
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<FileService> _logger;
    
    private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxProfileImageSize = 5 * 1024 * 1024; // 5MB
    private const long MaxBannerImageSize = 10 * 1024 * 1024; // 10MB

    public FileService(
        IWebHostEnvironment environment,
        UserManager<ApplicationUser> userManager,
        ILogger<FileService> logger)
    {
        _environment = environment;
        _userManager = userManager;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<FileUploadResponseDto> UploadProfileImageAsync(
        IFormFile file, 
        string userId, 
        CancellationToken cancellationToken = default)
    {
        // Validate file
        var validationResult = ValidateImageFile(file, MaxProfileImageSize);
        if (!validationResult.IsSuccess)
            return validationResult;

        // Upload file
        var uploadResult = await SaveFileAsync(file, "profiles", userId, cancellationToken);
        
        if (uploadResult.IsSuccess && !string.IsNullOrEmpty(uploadResult.FileUrl))
        {
            // Update user profile image URL
            await UpdateProfileImageUrlAsync(userId, uploadResult.FileUrl, cancellationToken);
        }
        
        return uploadResult;
    }

    /// <inheritdoc />
    public async Task<FileUploadResponseDto> UploadBannerImageAsync(
        IFormFile file, 
        string userId, 
        CancellationToken cancellationToken = default)
    {
        // Validate file
        var validationResult = ValidateImageFile(file, MaxBannerImageSize);
        if (!validationResult.IsSuccess)
            return validationResult;

        // Upload file
        var uploadResult = await SaveFileAsync(file, "banners", userId, cancellationToken);
        
        if (uploadResult.IsSuccess && !string.IsNullOrEmpty(uploadResult.FileUrl))
        {
            // Update user banner image URL
            await UpdateBannerImageUrlAsync(userId, uploadResult.FileUrl, cancellationToken);
        }
        
        return uploadResult;
    }

    /// <inheritdoc />
    public async Task<FileUploadResponseDto> UploadFileAsync(
        IFormFile file, 
        string folder, 
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            return new FileUploadResponseDto
            {
                IsSuccess = false,
                Message = "No file provided"
            };
        }

        return await SaveFileAsync(file, folder, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(fileUrl))
                return Task.FromResult(false);

            // Extract file path from URL
            var relativePath = fileUrl.TrimStart('/');
            var filePath = Path.Combine(_environment.WebRootPath, relativePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation("File deleted: {FilePath}", filePath);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting file: {FileUrl}", fileUrl);
            return Task.FromResult(false);
        }
    }

    /// <inheritdoc />
    public async Task<bool> UpdateProfileImageUrlAsync(
        string userId, 
        string imageUrl, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            // Delete old image if exists
            if (!string.IsNullOrEmpty(user.ProfileImageUrl))
            {
                await DeleteFileAsync(user.ProfileImageUrl, cancellationToken);
            }

            user.ProfileImageUrl = imageUrl;
            var result = await _userManager.UpdateAsync(user);
            
            return result.Succeeded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating profile image for user: {UserId}", userId);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> UpdateBannerImageUrlAsync(
        string userId, 
        string imageUrl, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            // Delete old banner if exists
            if (!string.IsNullOrEmpty(user.BannerImageUrl))
            {
                await DeleteFileAsync(user.BannerImageUrl, cancellationToken);
            }

            user.BannerImageUrl = imageUrl;
            var result = await _userManager.UpdateAsync(user);
            
            return result.Succeeded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating banner image for user: {UserId}", userId);
            return false;
        }
    }

    #region Private Methods

    private FileUploadResponseDto ValidateImageFile(IFormFile file, long maxSize)
    {
        if (file == null || file.Length == 0)
        {
            return new FileUploadResponseDto
            {
                IsSuccess = false,
                Message = "No file provided"
            };
        }

        if (file.Length > maxSize)
        {
            return new FileUploadResponseDto
            {
                IsSuccess = false,
                Message = $"File size exceeds maximum allowed size of {maxSize / (1024 * 1024)}MB"
            };
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedImageExtensions.Contains(extension))
        {
            return new FileUploadResponseDto
            {
                IsSuccess = false,
                Message = $"Invalid file type. Allowed types: {string.Join(", ", _allowedImageExtensions)}"
            };
        }

        return new FileUploadResponseDto { IsSuccess = true };
    }

    private async Task<FileUploadResponseDto> SaveFileAsync(
        IFormFile file, 
        string folder, 
        string? userId,
        CancellationToken cancellationToken)
    {
        try
        {
            // Create directory structure
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
            
            if (!string.IsNullOrEmpty(userId))
            {
                uploadsFolder = Path.Combine(uploadsFolder, userId);
            }
            
            Directory.CreateDirectory(uploadsFolder);

            // Generate unique filename
            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            // Save file
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);

            // Generate URL
            var relativePath = Path.Combine("uploads", folder);
            if (!string.IsNullOrEmpty(userId))
            {
                relativePath = Path.Combine(relativePath, userId);
            }
            relativePath = Path.Combine(relativePath, fileName);
            
            var fileUrl = "/" + relativePath.Replace("\\", "/");

            _logger.LogInformation("File uploaded successfully: {FileUrl}", fileUrl);

            return new FileUploadResponseDto
            {
                IsSuccess = true,
                Message = "File uploaded successfully",
                FileUrl = fileUrl,
                FileName = file.FileName,
                FileSize = file.Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file: {FileName}", file.FileName);
            
            return new FileUploadResponseDto
            {
                IsSuccess = false,
                Message = "Error uploading file. Please try again."
            };
        }
    }

    #endregion
}
