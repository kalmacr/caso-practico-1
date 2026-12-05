using System.Net.Http.Json;
using Earthquakes.Contracts;
using Earthquakes.Data;
using Microsoft.Extensions.Caching.Memory;

namespace Earthquakes.Api.Services;

public interface IUsgsEarthquakeService
{
    Task InitializeDatabaseIfEmptyAsync(CancellationToken cancellationToken = default);
}

public class UsgsEarthquakeService : IUsgsEarthquakeService
{
    private const string InitialLoadCacheKey = "usgs_initial_load_completed";

    private readonly HttpClient _httpClient;
    private readonly IEarthquakeRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly ILogger<UsgsEarthquakeService> _logger;

    public UsgsEarthquakeService(
        HttpClient httpClient,
        IEarthquakeRepository repository,
        IMemoryCache cache,
        IConfiguration configuration,
        ILogger<UsgsEarthquakeService> logger)
    {
        _httpClient = httpClient;
        _repository = repository;
        _cache = cache;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InitializeDatabaseIfEmptyAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(InitialLoadCacheKey, out bool alreadyChecked) && alreadyChecked)
        {
            return;
        }

        bool hasRecords = await _repository.HasAnyAsync(cancellationToken);
        int cacheMinutes = _configuration.GetValue<int?>("UsgsApi:CacheMinutes") ?? 30;

        if (hasRecords)
        {
            _cache.Set(InitialLoadCacheKey, true, TimeSpan.FromMinutes(cacheMinutes));
            return;
        }

        string? url = _configuration["UsgsApi:BaseUrl"]?.Trim();
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new InvalidOperationException("No se encontró la configuración UsgsApi:BaseUrl en appsettings.json.");
        }

        _logger.LogInformation("Consultando USGS en URL: {Url}", url);

        using HttpResponseMessage httpResponse = await _httpClient.GetAsync(url, cancellationToken);
        if (!httpResponse.IsSuccessStatusCode)
        {
            int statusCode = (int)httpResponse.StatusCode;
            string errorBody = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogError(
                "Error HTTP {StatusCode} ({ReasonPhrase}) desde USGS. Respuesta: {ErrorBody}",
                statusCode,
                httpResponse.ReasonPhrase,
                errorBody);

            throw new HttpRequestException(
                $"USGS devolvió {statusCode} ({httpResponse.ReasonPhrase}): {errorBody}",
                null,
                httpResponse.StatusCode);
        }

        UsgsGeoJsonResponse? response = await httpResponse.Content
            .ReadFromJsonAsync<UsgsGeoJsonResponse>(cancellationToken: cancellationToken);

        if (response?.Features is null || response.Features.Count == 0)
        {
            _logger.LogWarning("USGS no devolvió features para la consulta configurada.");
            return;
        }

        List<EarthquakeDto> dtos = response.Features
            .Where(f => !string.IsNullOrWhiteSpace(f.Id) && f.Properties is not null)
            .Select(MapFeatureToDto)
            .ToList();

        await _repository.AddRangeAsync(dtos, cancellationToken);
        _cache.Set(InitialLoadCacheKey, true, TimeSpan.FromMinutes(cacheMinutes));
    }

    private static EarthquakeDto MapFeatureToDto(UsgsFeature feature)
    {
        UsgsProperties props = feature.Properties!;
        List<decimal> coords = feature.Geometry?.Coordinates ?? new List<decimal>();

        decimal longitude = coords.Count > 0 ? coords[0] : 0m;
        decimal latitude = coords.Count > 1 ? coords[1] : 0m;
        decimal depth = coords.Count > 2 ? coords[2] : 0m;

        DateTime eventTimeUtc = props.Time.HasValue
            ? DateTimeOffset.FromUnixTimeMilliseconds(props.Time.Value).UtcDateTime
            : DateTime.UtcNow;

        string place = string.IsNullOrWhiteSpace(props.Place) ? "Ubicación no especificada" : props.Place.Trim();
        string country = ExtractCountryFromPlace(place);

        return new EarthquakeDto
        {
            ExternalId = feature.Id.Trim(),
            Title = string.IsNullOrWhiteSpace(props.Title) ? place : props.Title.Trim(),
            Place = place,
            Country = country,
            Magnitude = props.Mag ?? 0m,
            EventTimeUtc = eventTimeUtc,
            Longitude = longitude,
            Latitude = latitude,
            DepthKm = depth,
            DetailUrl = props.Url
        };
    }

    private static string ExtractCountryFromPlace(string place)
    {
        int lastCommaIndex = place.LastIndexOf(',');
        if (lastCommaIndex < 0 || lastCommaIndex == place.Length - 1)
        {
            return place;
        }

        return place[(lastCommaIndex + 1)..].Trim();
    }
}