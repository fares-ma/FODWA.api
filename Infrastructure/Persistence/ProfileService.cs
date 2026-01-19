using Domain.Enums;
using Domain.Models.Identity;
using Domain.Models.Lookups;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Services.Abstractions.DTOs.Lookups;
using Services.Abstractions.DTOs.Profile;
using Services.Abstractions.Interfaces;

namespace Persistence.Services;

/// <summary>
/// Profile management service implementation
/// </summary>
public class ProfileService : IProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public ProfileService(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<ProfileDto> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        if (user.UserType == UserType.Individual)
            return await GetIndividualProfileAsync(userId);
        else
            return await GetCompanyProfileAsync(userId);
    }

    public async Task<IndividualProfileDto> GetIndividualProfileAsync(string userId)
    {
        var user = await _context.Users
            .OfType<IndividualUser>()
            .Include(u => u.UserSkills)
                .ThenInclude(us => us.Skill)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        return new IndividualProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            ProfileImageUrl = user.ProfileImageUrl,
            BannerImageUrl = user.BannerImageUrl,
            AboutMe = user.AboutMe,
            Country = user.Country,
            City = user.City,
            UserType = "Individual",
            IsVerified = user.IsVerified,
            CreatedAt = user.CreatedAt,
            Gender = user.Gender?.ToString(),
            DateOfBirth = user.DateOfBirth,
            Age = user.Age,
            GeneralJob = user.GeneralJob,
            Specialization = user.Specialization,
            Skills = user.UserSkills.Select(us => new SkillDto
            {
                Id = us.SkillId,
                NameAr = us.Skill?.NameAr ?? string.Empty,
                NameEn = us.Skill?.NameEn ?? string.Empty,
                Description = us.Skill?.Description,
                DisplayOrder = us.Skill?.DisplayOrder ?? 0
            }).ToList()
        };
    }

    public async Task<CompanyProfileDto> GetCompanyProfileAsync(string userId)
    {
        var user = await _context.Users
            .OfType<CompanyUser>()
            .Include(u => u.BusinessSector)
            .Include(u => u.UserServices)
                .ThenInclude(us => us.Service)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        return new CompanyProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            ProfileImageUrl = user.ProfileImageUrl,
            BannerImageUrl = user.BannerImageUrl,
            AboutMe = user.AboutMe,
            Country = user.Country,
            City = user.City,
            UserType = "Company",
            IsVerified = user.IsVerified,
            CreatedAt = user.CreatedAt,
            BusinessSectorId = user.BusinessSectorId?.ToString(),
            BusinessSectorName = user.BusinessSector?.NameAr,
            TaxNumber = user.TaxNumber,
            CommercialRegistrationNumber = user.CommercialRegistrationNumber,
            WebsiteUrl = user.WebsiteUrl,
            Services = user.UserServices.Select(us => new ServiceDto
            {
                Id = us.ServiceId,
                NameAr = us.Service?.NameAr ?? string.Empty,
                NameEn = us.Service?.NameEn ?? string.Empty,
                Description = us.Service?.Description,
                IconUrl = us.Service?.IconUrl,
                DisplayOrder = us.Service?.DisplayOrder ?? 0
            }).ToList()
        };
    }

    public async Task<IndividualProfileDto> UpdateIndividualProfileAsync(string userId, UpdateIndividualProfileDto dto)
    {
        var user = await _context.Users
            .OfType<IndividualUser>()
            .Include(u => u.UserSkills)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        // Update base properties
        UpdateBaseProperties(user, dto);

        // Update individual-specific properties
        if (dto.Gender != null && Enum.TryParse<Gender>(dto.Gender, out var gender))
            user.Gender = gender;
        if (dto.DateOfBirth.HasValue)
            user.DateOfBirth = dto.DateOfBirth;
        if (dto.GeneralJob != null)
            user.GeneralJob = dto.GeneralJob;
        if (dto.Specialization != null)
            user.Specialization = dto.Specialization;

        // Update skills if provided
        if (dto.SkillIds != null)
        {
            // Remove existing skills
            _context.UserSkills.RemoveRange(user.UserSkills);
            
            // Add new skills
            foreach (var skillId in dto.SkillIds)
            {
                _context.UserSkills.Add(new UserSkill
                {
                    UserId = userId,
                    SkillId = skillId
                });
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetIndividualProfileAsync(userId);
    }

    public async Task<CompanyProfileDto> UpdateCompanyProfileAsync(string userId, UpdateCompanyProfileDto dto)
    {
        var user = await _context.Users
            .OfType<CompanyUser>()
            .Include(u => u.UserServices)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        // Update base properties
        UpdateBaseProperties(user, dto);

        // Update company-specific properties
        if (dto.BusinessSectorId.HasValue)
            user.BusinessSectorId = dto.BusinessSectorId;
        if (dto.TaxNumber != null)
            user.TaxNumber = dto.TaxNumber;
        if (dto.CommercialRegistrationNumber != null)
            user.CommercialRegistrationNumber = dto.CommercialRegistrationNumber;
        if (dto.WebsiteUrl != null)
            user.WebsiteUrl = dto.WebsiteUrl;

        // Update services if provided
        if (dto.ServiceIds != null)
        {
            // Remove existing services
            _context.UserServices.RemoveRange(user.UserServices);
            
            // Add new services
            foreach (var serviceId in dto.ServiceIds)
            {
                _context.UserServices.Add(new UserService
                {
                    UserId = userId,
                    ServiceId = serviceId
                });
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetCompanyProfileAsync(userId);
    }

    public async Task UpdateProfileImageAsync(string userId, string imageUrl)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        user.ProfileImageUrl = imageUrl;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
    }

    public async Task UpdateBannerImageAsync(string userId, string imageUrl)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        user.BannerImageUrl = imageUrl;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
    }

    public async Task RemoveProfileImageAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        user.ProfileImageUrl = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
    }

    public async Task RemoveBannerImageAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        user.BannerImageUrl = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
    }

    public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmNewPassword)
            throw new ArgumentException("كلمة المرور الجديدة غير متطابقة");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        
        if (!result.Succeeded)
            throw new ArgumentException(string.Join(", ", result.Errors.Select(e => e.Description)));

        return true;
    }

    public async Task AddSkillsAsync(string userId, List<Guid> skillIds)
    {
        var user = await _context.Users
            .OfType<IndividualUser>()
            .Include(u => u.UserSkills)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        var existingSkillIds = user.UserSkills.Select(us => us.SkillId).ToHashSet();

        foreach (var skillId in skillIds.Where(id => !existingSkillIds.Contains(id)))
        {
            _context.UserSkills.Add(new UserSkill
            {
                UserId = userId,
                SkillId = skillId
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveSkillAsync(string userId, Guid skillId)
    {
        var userSkill = await _context.UserSkills
            .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillId == skillId);

        if (userSkill != null)
        {
            _context.UserSkills.Remove(userSkill);
            await _context.SaveChangesAsync();
        }
    }

    public async Task AddServicesAsync(string userId, List<Guid> serviceIds)
    {
        var user = await _context.Users
            .OfType<CompanyUser>()
            .Include(u => u.UserServices)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("المستخدم غير موجود");

        var existingServiceIds = user.UserServices.Select(us => us.ServiceId).ToHashSet();

        foreach (var serviceId in serviceIds.Where(id => !existingServiceIds.Contains(id)))
        {
            _context.UserServices.Add(new UserService
            {
                UserId = userId,
                ServiceId = serviceId
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveServiceAsync(string userId, Guid serviceId)
    {
        var userService = await _context.UserServices
            .FirstOrDefaultAsync(us => us.UserId == userId && us.ServiceId == serviceId);

        if (userService != null)
        {
            _context.UserServices.Remove(userService);
            await _context.SaveChangesAsync();
        }
    }

    private void UpdateBaseProperties(ApplicationUser user, UpdateProfileDto dto)
    {
        if (dto.FullName != null)
            user.FullName = dto.FullName;
        if (dto.PhoneNumber != null)
            user.PhoneNumber = dto.PhoneNumber;
        if (dto.AboutMe != null)
            user.AboutMe = dto.AboutMe;
        if (dto.Country != null)
            user.Country = dto.Country;
        if (dto.City != null)
            user.City = dto.City;
        if (dto.Street != null)
            user.Street = dto.Street;
        if (dto.BuildingNumber != null)
            user.BuildingNumber = dto.BuildingNumber;
        if (dto.ApartmentNumber != null)
            user.ApartmentNumber = dto.ApartmentNumber;
    }
}
