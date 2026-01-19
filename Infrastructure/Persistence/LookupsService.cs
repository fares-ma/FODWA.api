using Domain.Models.Lookups;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence.Data;
using Services.Abstractions.DTOs.Lookups;
using Services.Abstractions.Interfaces;

namespace Persistence.Services;

/// <summary>
/// Implementation of lookups service
/// </summary>
public class LookupsService : ILookupsService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LookupsService> _logger;

    public LookupsService(
        ApplicationDbContext context,
        ILogger<LookupsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Skills

    /// <inheritdoc />
    public async Task<IEnumerable<SkillDto>> GetSkillsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Skills
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => MapToSkillDto(s))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SkillDto?> GetSkillByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var skill = await _context.Skills
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive && !s.IsDeleted, cancellationToken);
        
        return skill != null ? MapToSkillDto(skill) : null;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<SkillDto>> SearchSkillsAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetSkillsAsync(cancellationToken);

        var term = searchTerm.ToLower();
        
        return await _context.Skills
            .Where(s => s.IsActive && !s.IsDeleted && 
                   (s.NameEn.ToLower().Contains(term) || s.NameAr.Contains(term)))
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => MapToSkillDto(s))
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region Services

    /// <inheritdoc />
    public async Task<IEnumerable<ServiceDto>> GetServicesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Services
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => MapToServiceDto(s))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ServiceDto?> GetServiceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive && !s.IsDeleted, cancellationToken);
        
        return service != null ? MapToServiceDto(service) : null;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ServiceDto>> SearchServicesAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetServicesAsync(cancellationToken);

        var term = searchTerm.ToLower();
        
        return await _context.Services
            .Where(s => s.IsActive && !s.IsDeleted && 
                   (s.NameEn.ToLower().Contains(term) || s.NameAr.Contains(term)))
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => MapToServiceDto(s))
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region Sectors

    /// <inheritdoc />
    public async Task<IEnumerable<SectorDto>> GetSectorsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sectors
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => MapToSectorDto(s))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SectorDto?> GetSectorByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sector = await _context.Sectors
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive && !s.IsDeleted, cancellationToken);
        
        return sector != null ? MapToSectorDto(sector) : null;
    }

    #endregion

    #region Countries & Cities

    /// <inheritdoc />
    public Task<IEnumerable<CountryDto>> GetCountriesAsync(CancellationToken cancellationToken = default)
    {
        // Static list of countries (can be moved to database later)
        var countries = new List<CountryDto>
        {
            new() { Code = "SA", NameAr = "المملكة العربية السعودية", NameEn = "Saudi Arabia", PhoneCode = "+966", Flag = "🇸🇦" },
            new() { Code = "AE", NameAr = "الإمارات العربية المتحدة", NameEn = "United Arab Emirates", PhoneCode = "+971", Flag = "🇦🇪" },
            new() { Code = "EG", NameAr = "مصر", NameEn = "Egypt", PhoneCode = "+20", Flag = "🇪🇬" },
            new() { Code = "JO", NameAr = "الأردن", NameEn = "Jordan", PhoneCode = "+962", Flag = "🇯🇴" },
            new() { Code = "KW", NameAr = "الكويت", NameEn = "Kuwait", PhoneCode = "+965", Flag = "🇰🇼" },
            new() { Code = "BH", NameAr = "البحرين", NameEn = "Bahrain", PhoneCode = "+973", Flag = "🇧🇭" },
            new() { Code = "QA", NameAr = "قطر", NameEn = "Qatar", PhoneCode = "+974", Flag = "🇶🇦" },
            new() { Code = "OM", NameAr = "عمان", NameEn = "Oman", PhoneCode = "+968", Flag = "🇴🇲" },
            new() { Code = "LB", NameAr = "لبنان", NameEn = "Lebanon", PhoneCode = "+961", Flag = "🇱🇧" },
            new() { Code = "SY", NameAr = "سوريا", NameEn = "Syria", PhoneCode = "+963", Flag = "🇸🇾" },
            new() { Code = "IQ", NameAr = "العراق", NameEn = "Iraq", PhoneCode = "+964", Flag = "🇮🇶" },
            new() { Code = "YE", NameAr = "اليمن", NameEn = "Yemen", PhoneCode = "+967", Flag = "🇾🇪" },
            new() { Code = "PS", NameAr = "فلسطين", NameEn = "Palestine", PhoneCode = "+970", Flag = "🇵🇸" },
            new() { Code = "LY", NameAr = "ليبيا", NameEn = "Libya", PhoneCode = "+218", Flag = "🇱🇾" },
            new() { Code = "TN", NameAr = "تونس", NameEn = "Tunisia", PhoneCode = "+216", Flag = "🇹🇳" },
            new() { Code = "DZ", NameAr = "الجزائر", NameEn = "Algeria", PhoneCode = "+213", Flag = "🇩🇿" },
            new() { Code = "MA", NameAr = "المغرب", NameEn = "Morocco", PhoneCode = "+212", Flag = "🇲🇦" },
            new() { Code = "SD", NameAr = "السودان", NameEn = "Sudan", PhoneCode = "+249", Flag = "🇸🇩" },
        };

        return Task.FromResult<IEnumerable<CountryDto>>(countries.OrderBy(c => c.NameEn));
    }

    /// <inheritdoc />
    public Task<IEnumerable<CityDto>> GetCitiesAsync(string countryCode, CancellationToken cancellationToken = default)
    {
        // Static list of cities (can be moved to database later)
        var allCities = new Dictionary<string, List<CityDto>>
        {
            ["SA"] = new()
            {
                new() { Id = 1, NameAr = "الرياض", NameEn = "Riyadh", CountryCode = "SA" },
                new() { Id = 2, NameAr = "جدة", NameEn = "Jeddah", CountryCode = "SA" },
                new() { Id = 3, NameAr = "مكة المكرمة", NameEn = "Mecca", CountryCode = "SA" },
                new() { Id = 4, NameAr = "المدينة المنورة", NameEn = "Medina", CountryCode = "SA" },
                new() { Id = 5, NameAr = "الدمام", NameEn = "Dammam", CountryCode = "SA" },
                new() { Id = 6, NameAr = "الخبر", NameEn = "Khobar", CountryCode = "SA" },
                new() { Id = 7, NameAr = "الظهران", NameEn = "Dhahran", CountryCode = "SA" },
                new() { Id = 8, NameAr = "الطائف", NameEn = "Taif", CountryCode = "SA" },
                new() { Id = 9, NameAr = "تبوك", NameEn = "Tabuk", CountryCode = "SA" },
                new() { Id = 10, NameAr = "أبها", NameEn = "Abha", CountryCode = "SA" },
            },
            ["AE"] = new()
            {
                new() { Id = 11, NameAr = "دبي", NameEn = "Dubai", CountryCode = "AE" },
                new() { Id = 12, NameAr = "أبوظبي", NameEn = "Abu Dhabi", CountryCode = "AE" },
                new() { Id = 13, NameAr = "الشارقة", NameEn = "Sharjah", CountryCode = "AE" },
                new() { Id = 14, NameAr = "عجمان", NameEn = "Ajman", CountryCode = "AE" },
                new() { Id = 15, NameAr = "رأس الخيمة", NameEn = "Ras Al Khaimah", CountryCode = "AE" },
            },
            ["EG"] = new()
            {
                new() { Id = 16, NameAr = "القاهرة", NameEn = "Cairo", CountryCode = "EG" },
                new() { Id = 17, NameAr = "الإسكندرية", NameEn = "Alexandria", CountryCode = "EG" },
                new() { Id = 18, NameAr = "الجيزة", NameEn = "Giza", CountryCode = "EG" },
                new() { Id = 19, NameAr = "شرم الشيخ", NameEn = "Sharm El Sheikh", CountryCode = "EG" },
                new() { Id = 20, NameAr = "الأقصر", NameEn = "Luxor", CountryCode = "EG" },
            },
            ["PS"] = new()
            {
                new() { Id = 21, NameAr = "غزة", NameEn = "Gaza", CountryCode = "PS" },
                new() { Id = 22, NameAr = "رام الله", NameEn = "Ramallah", CountryCode = "PS" },
                new() { Id = 23, NameAr = "نابلس", NameEn = "Nablus", CountryCode = "PS" },
                new() { Id = 24, NameAr = "الخليل", NameEn = "Hebron", CountryCode = "PS" },
                new() { Id = 25, NameAr = "بيت لحم", NameEn = "Bethlehem", CountryCode = "PS" },
                new() { Id = 26, NameAr = "جنين", NameEn = "Jenin", CountryCode = "PS" },
                new() { Id = 27, NameAr = "طولكرم", NameEn = "Tulkarm", CountryCode = "PS" },
                new() { Id = 28, NameAr = "قلقيلية", NameEn = "Qalqilya", CountryCode = "PS" },
            },
            ["JO"] = new()
            {
                new() { Id = 29, NameAr = "عمان", NameEn = "Amman", CountryCode = "JO" },
                new() { Id = 30, NameAr = "إربد", NameEn = "Irbid", CountryCode = "JO" },
                new() { Id = 31, NameAr = "الزرقاء", NameEn = "Zarqa", CountryCode = "JO" },
                new() { Id = 32, NameAr = "العقبة", NameEn = "Aqaba", CountryCode = "JO" },
            },
        };

        var cities = allCities.TryGetValue(countryCode.ToUpper(), out var cityList) 
            ? cityList 
            : new List<CityDto>();

        return Task.FromResult<IEnumerable<CityDto>>(cities.OrderBy(c => c.NameEn));
    }

    #endregion

    #region Jobs & Specializations

    /// <inheritdoc />
    public Task<IEnumerable<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default)
    {
        // Static list of jobs (can be moved to database later)
        var jobs = new List<JobDto>
        {
            new() { Id = 1, NameAr = "تقنية المعلومات", NameEn = "IT" },
            new() { Id = 2, NameAr = "التسويق", NameEn = "Marketing" },
            new() { Id = 3, NameAr = "المبيعات", NameEn = "Sales" },
            new() { Id = 4, NameAr = "الموارد البشرية", NameEn = "Human Resources" },
            new() { Id = 5, NameAr = "المالية والمحاسبة", NameEn = "Finance & Accounting" },
            new() { Id = 6, NameAr = "الإدارة", NameEn = "Management" },
            new() { Id = 7, NameAr = "التصميم", NameEn = "Design" },
            new() { Id = 8, NameAr = "الهندسة", NameEn = "Engineering" },
            new() { Id = 9, NameAr = "الرعاية الصحية", NameEn = "Healthcare" },
            new() { Id = 10, NameAr = "التعليم", NameEn = "Education" },
            new() { Id = 11, NameAr = "القانون", NameEn = "Legal" },
            new() { Id = 12, NameAr = "خدمة العملاء", NameEn = "Customer Service" },
            new() { Id = 13, NameAr = "الإعلام والصحافة", NameEn = "Media & Journalism" },
            new() { Id = 14, NameAr = "البناء والتشييد", NameEn = "Construction" },
            new() { Id = 15, NameAr = "أخرى", NameEn = "Other" },
        };

        return Task.FromResult<IEnumerable<JobDto>>(jobs.OrderBy(j => j.Id));
    }

    /// <inheritdoc />
    public Task<IEnumerable<SpecializationDto>> GetSpecializationsAsync(CancellationToken cancellationToken = default)
    {
        var specializations = GetAllSpecializations();
        return Task.FromResult<IEnumerable<SpecializationDto>>(specializations.OrderBy(s => s.NameEn));
    }

    /// <inheritdoc />
    public Task<IEnumerable<SpecializationDto>> GetSpecializationsBySectorAsync(Guid sectorId, CancellationToken cancellationToken = default)
    {
        var specializations = GetAllSpecializations()
            .Where(s => s.SectorId == sectorId);
        
        return Task.FromResult<IEnumerable<SpecializationDto>>(specializations.OrderBy(s => s.NameEn));
    }

    private static List<SpecializationDto> GetAllSpecializations()
    {
        return new List<SpecializationDto>
        {
            // IT Specializations
            new() { Id = 1, NameAr = "تطوير الويب", NameEn = "Web Development" },
            new() { Id = 2, NameAr = "تطوير تطبيقات الموبايل", NameEn = "Mobile Development" },
            new() { Id = 3, NameAr = "الذكاء الاصطناعي", NameEn = "Artificial Intelligence" },
            new() { Id = 4, NameAr = "تحليل البيانات", NameEn = "Data Analysis" },
            new() { Id = 5, NameAr = "أمن المعلومات", NameEn = "Cybersecurity" },
            new() { Id = 6, NameAr = "الحوسبة السحابية", NameEn = "Cloud Computing" },
            new() { Id = 7, NameAr = "DevOps", NameEn = "DevOps" },
            
            // Design Specializations
            new() { Id = 8, NameAr = "تصميم واجهات المستخدم", NameEn = "UI/UX Design" },
            new() { Id = 9, NameAr = "التصميم الجرافيكي", NameEn = "Graphic Design" },
            new() { Id = 10, NameAr = "تصميم ثلاثي الأبعاد", NameEn = "3D Design" },
            new() { Id = 11, NameAr = "تصميم المنتجات", NameEn = "Product Design" },
            
            // Marketing Specializations
            new() { Id = 12, NameAr = "التسويق الرقمي", NameEn = "Digital Marketing" },
            new() { Id = 13, NameAr = "إدارة وسائل التواصل", NameEn = "Social Media Management" },
            new() { Id = 14, NameAr = "كتابة المحتوى", NameEn = "Content Writing" },
            new() { Id = 15, NameAr = "تحسين محركات البحث", NameEn = "SEO" },
        };
    }

    #endregion

    #region Mapping Methods

    private static SkillDto MapToSkillDto(Skill skill)
    {
        return new SkillDto
        {
            Id = skill.Id,
            NameAr = skill.NameAr,
            NameEn = skill.NameEn,
            Description = skill.Description,
            DisplayOrder = skill.DisplayOrder
        };
    }

    private static ServiceDto MapToServiceDto(Service service)
    {
        return new ServiceDto
        {
            Id = service.Id,
            NameAr = service.NameAr,
            NameEn = service.NameEn,
            Description = service.Description,
            IconUrl = service.IconUrl,
            DisplayOrder = service.DisplayOrder
        };
    }

    private static SectorDto MapToSectorDto(Sector sector)
    {
        return new SectorDto
        {
            Id = sector.Id,
            NameAr = sector.NameAr,
            NameEn = sector.NameEn,
            Description = sector.Description,
            IconUrl = sector.IconUrl,
            DisplayOrder = sector.DisplayOrder
        };
    }

    #endregion
}
