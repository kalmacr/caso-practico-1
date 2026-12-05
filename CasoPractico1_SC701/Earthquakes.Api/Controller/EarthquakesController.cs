using Earthquakes.Contracts;
using Earthquakes.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Earthquakes.Api.Services;

[ApiController]
[Route("api/[controller]")]
public class EarthquakesController : ControllerBase
{
    private readonly IEarthquakeRepository _repository;
    private readonly IRestCountriesService _restCountriesService;
    private readonly IUsgsEarthquakeService _usgsService;
    private readonly IMemoryCache _cache;

    public EarthquakesController(
        IEarthquakeRepository repository,
        IRestCountriesService restCountriesService,
        IUsgsEarthquakeService usgsService,
        IMemoryCache cache)
    {
        _repository = repository;
        _restCountriesService = restCountriesService;
        _usgsService = usgsService;
        _cache = cache;
    }

    [HttpGet("by-country")]
    public async Task<ActionResult<CountryEarthquakeSearchResponseDto>> GetByCountry(
        [FromQuery] string country,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(country) || country.Trim().Length > 100)
        {
            return BadRequest(new { message = "Debe proporcionar un nombre de país válido (máximo 100 caracteres)." });
        }

        string cleanCountry = country.Trim();
        await _usgsService.InitializeDatabaseIfEmptyAsync(cancellationToken);

        string searchCacheKey = $"search_country_{cleanCountry.ToLowerInvariant()}";
        if (_cache.TryGetValue(searchCacheKey, out CountryEarthquakeSearchResponseDto? cachedResult) && cachedResult is not null)
        {
            return Ok(cachedResult);
        }

        List<EarthquakeDto> earthquakes = await _repository.SearchByCountryAsync(cleanCountry, cancellationToken);
        CountryInfoDto? countryInfo = await _restCountriesService.GetCountryInfoAsync(cleanCountry, cancellationToken);

        if (countryInfo is null && earthquakes.Count == 0)
        {
            return NotFound(new { message = $"No se encontró información ni registros sísmicos para '{cleanCountry}'." });
        }

        CountryEarthquakeSearchResponseDto response = new()
        {
            SearchedCountry = cleanCountry,
            Country = countryInfo,
            Earthquakes = earthquakes
        };

        _cache.Set(searchCacheKey, response, TimeSpan.FromMinutes(15));
        return Ok(response);
    }
}