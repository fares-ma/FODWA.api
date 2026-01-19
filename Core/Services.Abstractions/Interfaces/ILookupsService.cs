using Services.Abstractions.DTOs.Lookups;

namespace Services.Abstractions.Interfaces;

/// <summary>
/// Lookups service interface for retrieving dropdown/select data
/// </summary>
public interface ILookupsService
{
    #region Skills
    
    /// <summary>
    /// Get all active skills
    /// </summary>
    Task<IEnumerable<SkillDto>> GetSkillsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get skill by ID
    /// </summary>
    Task<SkillDto?> GetSkillByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Search skills by name
    /// </summary>
    Task<IEnumerable<SkillDto>> SearchSkillsAsync(string searchTerm, CancellationToken cancellationToken = default);
    
    #endregion

    #region Services
    
    /// <summary>
    /// Get all active services
    /// </summary>
    Task<IEnumerable<ServiceDto>> GetServicesAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get service by ID
    /// </summary>
    Task<ServiceDto?> GetServiceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Search services by name
    /// </summary>
    Task<IEnumerable<ServiceDto>> SearchServicesAsync(string searchTerm, CancellationToken cancellationToken = default);
    
    #endregion

    #region Sectors
    
    /// <summary>
    /// Get all active business sectors
    /// </summary>
    Task<IEnumerable<SectorDto>> GetSectorsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get sector by ID
    /// </summary>
    Task<SectorDto?> GetSectorByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    #endregion

    #region Countries & Cities
    
    /// <summary>
    /// Get all countries
    /// </summary>
    Task<IEnumerable<CountryDto>> GetCountriesAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get cities by country code
    /// </summary>
    Task<IEnumerable<CityDto>> GetCitiesAsync(string countryCode, CancellationToken cancellationToken = default);
    
    #endregion

    #region Jobs & Specializations
    
    /// <summary>
    /// Get all job titles
    /// </summary>
    Task<IEnumerable<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get all specializations
    /// </summary>
    Task<IEnumerable<SpecializationDto>> GetSpecializationsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get specializations by sector
    /// </summary>
    Task<IEnumerable<SpecializationDto>> GetSpecializationsBySectorAsync(Guid sectorId, CancellationToken cancellationToken = default);
    
    #endregion
}
