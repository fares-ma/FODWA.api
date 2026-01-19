using Microsoft.AspNetCore.Mvc;
using Services.Abstractions.DTOs.Lookups;
using Services.Abstractions.Interfaces;

namespace FODWA.api.Controllers;

/// <summary>
/// Lookups Controller - Provides dropdown/select data for forms
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LookupsController : ControllerBase
{
    private readonly ILookupsService _lookupsService;
    private readonly ILogger<LookupsController> _logger;

    public LookupsController(
        ILookupsService lookupsService,
        ILogger<LookupsController> logger)
    {
        _lookupsService = lookupsService;
        _logger = logger;
    }

    #region Skills

    /// <summary>
    /// Get all active skills
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of skills</returns>
    [HttpGet("skills")]
    [ProducesResponseType(typeof(IEnumerable<SkillDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSkills(CancellationToken cancellationToken)
    {
        var skills = await _lookupsService.GetSkillsAsync(cancellationToken);
        return Ok(skills);
    }

    /// <summary>
    /// Get skill by ID
    /// </summary>
    /// <param name="id">Skill ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Skill details</returns>
    [HttpGet("skills/{id:guid}")]
    [ProducesResponseType(typeof(SkillDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSkillById(Guid id, CancellationToken cancellationToken)
    {
        var skill = await _lookupsService.GetSkillByIdAsync(id, cancellationToken);
        
        if (skill == null)
            return NotFound();
        
        return Ok(skill);
    }

    /// <summary>
    /// Search skills by name
    /// </summary>
    /// <param name="q">Search term</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Matching skills</returns>
    [HttpGet("skills/search")]
    [ProducesResponseType(typeof(IEnumerable<SkillDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchSkills([FromQuery] string q, CancellationToken cancellationToken)
    {
        var skills = await _lookupsService.SearchSkillsAsync(q, cancellationToken);
        return Ok(skills);
    }

    #endregion

    #region Services

    /// <summary>
    /// Get all active services
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of services</returns>
    [HttpGet("services")]
    [ProducesResponseType(typeof(IEnumerable<ServiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices(CancellationToken cancellationToken)
    {
        var services = await _lookupsService.GetServicesAsync(cancellationToken);
        return Ok(services);
    }

    /// <summary>
    /// Get service by ID
    /// </summary>
    /// <param name="id">Service ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Service details</returns>
    [HttpGet("services/{id:guid}")]
    [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetServiceById(Guid id, CancellationToken cancellationToken)
    {
        var service = await _lookupsService.GetServiceByIdAsync(id, cancellationToken);
        
        if (service == null)
            return NotFound();
        
        return Ok(service);
    }

    /// <summary>
    /// Search services by name
    /// </summary>
    /// <param name="q">Search term</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Matching services</returns>
    [HttpGet("services/search")]
    [ProducesResponseType(typeof(IEnumerable<ServiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchServices([FromQuery] string q, CancellationToken cancellationToken)
    {
        var services = await _lookupsService.SearchServicesAsync(q, cancellationToken);
        return Ok(services);
    }

    #endregion

    #region Sectors

    /// <summary>
    /// Get all active business sectors
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of sectors</returns>
    [HttpGet("sectors")]
    [ProducesResponseType(typeof(IEnumerable<SectorDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSectors(CancellationToken cancellationToken)
    {
        var sectors = await _lookupsService.GetSectorsAsync(cancellationToken);
        return Ok(sectors);
    }

    /// <summary>
    /// Get sector by ID
    /// </summary>
    /// <param name="id">Sector ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Sector details</returns>
    [HttpGet("sectors/{id:guid}")]
    [ProducesResponseType(typeof(SectorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSectorById(Guid id, CancellationToken cancellationToken)
    {
        var sector = await _lookupsService.GetSectorByIdAsync(id, cancellationToken);
        
        if (sector == null)
            return NotFound();
        
        return Ok(sector);
    }

    #endregion

    #region Countries & Cities

    /// <summary>
    /// Get all countries
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of countries</returns>
    [HttpGet("countries")]
    [ProducesResponseType(typeof(IEnumerable<CountryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCountries(CancellationToken cancellationToken)
    {
        var countries = await _lookupsService.GetCountriesAsync(cancellationToken);
        return Ok(countries);
    }

    /// <summary>
    /// Get cities by country code
    /// </summary>
    /// <param name="countryCode">Country code (e.g., SA, AE, EG)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of cities in the country</returns>
    [HttpGet("cities/{countryCode}")]
    [ProducesResponseType(typeof(IEnumerable<CityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCities(string countryCode, CancellationToken cancellationToken)
    {
        var cities = await _lookupsService.GetCitiesAsync(countryCode, cancellationToken);
        return Ok(cities);
    }

    #endregion

    #region Jobs & Specializations

    /// <summary>
    /// Get all job titles
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of jobs</returns>
    [HttpGet("jobs")]
    [ProducesResponseType(typeof(IEnumerable<JobDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetJobs(CancellationToken cancellationToken)
    {
        var jobs = await _lookupsService.GetJobsAsync(cancellationToken);
        return Ok(jobs);
    }

    /// <summary>
    /// Get all specializations
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of specializations</returns>
    [HttpGet("specializations")]
    [ProducesResponseType(typeof(IEnumerable<SpecializationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSpecializations(CancellationToken cancellationToken)
    {
        var specializations = await _lookupsService.GetSpecializationsAsync(cancellationToken);
        return Ok(specializations);
    }

    /// <summary>
    /// Get specializations by sector
    /// </summary>
    /// <param name="sectorId">Sector ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of specializations in the sector</returns>
    [HttpGet("specializations/by-sector/{sectorId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<SpecializationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSpecializationsBySector(Guid sectorId, CancellationToken cancellationToken)
    {
        var specializations = await _lookupsService.GetSpecializationsBySectorAsync(sectorId, cancellationToken);
        return Ok(specializations);
    }

    #endregion
}
