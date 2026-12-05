using System.Net.Http.Headers;
using System.Text.Json;
using Earthquakes.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace Earthquakes.Api.Services;

public interface IRestCountriesService
{
    Task<CountryInfoDto?> GetCountryInfoAsync(string countryName, CancellationToken cancellationToken = default);
}

public class RestCountriesService : IRestCountriesService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RestCountriesService> _logger;

    public RestCountriesService(
        HttpClient httpClient,
        IMemoryCache cache,
        IConfiguration configuration,
        ILogger<RestCountriesService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _configuration = configuration;
        _logger = logger;
    }

    //public async Task<CountryInfoDto?> GetCountryInfoAsync(string countryName, CancellationToken cancellationToken = default)
    //{
    //    string normalizedCountry = countryName.Trim();
    //    string cacheKey = $"restcountry_{normalizedCountry.ToLowerInvariant()}";

    //    if (_cache.TryGetValue(cacheKey, out CountryInfoDto? cachedCountry))
    //    {
    //        return cachedCountry;
    //    }

    //    string? baseUrl = _configuration["RestCountriesApi:BaseUrl"]?.Trim();
    //    string? apiKey = _configuration["RestCountriesApi:ApiKey"]?.Trim();
    //    int cacheMinutes = _configuration.GetValue<int?>("RestCountriesApi:CacheMinutes") ?? 60;

    //    if (string.IsNullOrWhiteSpace(baseUrl))
    //    {
    //        throw new InvalidOperationException("No se encontró RestCountriesApi:BaseUrl en appsettings.json.");
    //    }

    //    string requestUrl = $"{baseUrl.TrimEnd('/')}/{Uri.EscapeDataString(normalizedCountry)}";
    //    using HttpRequestMessage request = new(HttpMethod.Get, requestUrl);

    //    if (!string.IsNullOrWhiteSpace(apiKey) &&
    //        !apiKey.Equals("TU_API_KEY_AQUI", StringComparison.OrdinalIgnoreCase))
    //    {
    //        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    //    }

    //    using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
    //    string json = await response.Content.ReadAsStringAsync(cancellationToken);

    //    if (!response.IsSuccessStatusCode)
    //    {
    //        _logger.LogWarning(
    //            "REST Countries v5 devolvió {StatusCode} para '{Country}'. Respuesta: {Body}",
    //            (int)response.StatusCode,
    //            normalizedCountry,
    //            json);
    //        return null;
    //    }

    //    CountryInfoDto? info = TryMapV5Country(json, normalizedCountry);
    //    if (info is null)
    //    {
    //        _logger.LogWarning(
    //            "No se pudo mapear el JSON de REST Countries v5 para '{Country}'. Respuesta: {Body}",
    //            normalizedCountry,
    //            json);
    //        return null;
    //    }

    //    _cache.Set(cacheKey, info, TimeSpan.FromMinutes(cacheMinutes));
    //    return info;
    //}
    public async Task<CountryInfoDto?> GetCountryInfoAsync(string countryName, CancellationToken cancellationToken = default)
    {
        string normalizedCountry = countryName.Trim();
        string cacheKey = $"restcountry_v2_{normalizedCountry.ToLowerInvariant()}";

        if (_cache.TryGetValue(cacheKey, out CountryInfoDto? cachedCountry))
        {
            return cachedCountry;
        }

        string? baseUrl = _configuration["RestCountriesApi:BaseUrl"]?.Trim();
        string? apiKey = _configuration["RestCountriesApi:ApiKey"]?.Trim();
        int cacheMinutes = _configuration.GetValue<int?>("RestCountriesApi:CacheMinutes") ?? 60;

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("No se encontró RestCountriesApi:BaseUrl en appsettings.json.");
        }

        string requestUrl = $"{baseUrl.TrimEnd('/')}/{Uri.EscapeDataString(normalizedCountry)}";
        using HttpRequestMessage request = new(HttpMethod.Get, requestUrl);

        if (!string.IsNullOrWhiteSpace(apiKey) &&
            !apiKey.Equals("TU_API_KEY_AQUI", StringComparison.OrdinalIgnoreCase))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
        string json = await response.Content.ReadAsStringAsync(cancellationToken);

        _logger.LogInformation("REST Countries v5 JSON para '{Country}': {Json}", normalizedCountry, json);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "REST Countries v5 devolvió {StatusCode} para '{Country}'. Respuesta: {Body}",
                (int)response.StatusCode,
                normalizedCountry,
                json);
            return null;
        }

        CountryInfoDto? info = TryMapV5Country(json, normalizedCountry);
        if (info is null)
        {
            _logger.LogWarning(
                "No se pudo mapear el JSON de REST Countries v5 para '{Country}'. Respuesta: {Body}",
                normalizedCountry,
                json);
            return null;
        }

        _cache.Set(cacheKey, info, TimeSpan.FromMinutes(cacheMinutes));
        return info;
    }

    
    private CountryInfoDto? TryMapV5Country(string json, string countryName)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            // Aquí se pasa countryName para buscar el país que coincida
            JsonElement countryObj = FindFirstCountryObject(root, countryName);
            if (countryObj.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            string common = ExtractString(countryObj, "names", "common")
                ?? ExtractString(countryObj, "name", "common")
                ?? ExtractString(countryObj, "common")
                ?? countryName;

            string official = ExtractString(countryObj, "names", "official")
                ?? ExtractString(countryObj, "name", "official")
                ?? ExtractString(countryObj, "official")
                ?? common;

            string capital = ExtractFirstStringOrArrayItem(countryObj, "capitals")
                ?? ExtractFirstStringOrArrayItem(countryObj, "capital")
                ?? "N/A";

            string region = ExtractString(countryObj, "region")
                ?? ExtractString(countryObj, "geography", "region")
                ?? "N/A";

            string subregion = ExtractString(countryObj, "subregion")
                ?? ExtractString(countryObj, "geography", "subregion")
                ?? "N/A";

            long population = ExtractLong(countryObj, "population")
                ?? ExtractLong(countryObj, "demographics", "population")
                ?? 0L;

            string flagUrl = ExtractString(countryObj, "flag", "url_png")
                ?? ExtractString(countryObj, "flag", "url_svg")
                ?? ExtractString(countryObj, "flag", "png_url")
                ?? ExtractString(countryObj, "flag", "svg_url")
                ?? ExtractString(countryObj, "flags", "png")
                ?? ExtractString(countryObj, "flags", "svg")
                ?? ExtractString(countryObj, "flag_url")
                ?? string.Empty;

            return new CountryInfoDto
            {
                Name = common,
                OfficialName = official,
                Capital = capital,
                Region = region,
                Subregion = subregion,
                Population = population,
                FlagUrl = flagUrl
            };
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Error al parsear JSON v5 para '{Country}': {Body}", countryName, json);
            return null;
        }
    }

    private static JsonElement FindFirstCountryObject(JsonElement element, string searchedCountry)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            JsonElement firstObj = default;
            foreach (JsonElement item in element.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                if (firstObj.ValueKind == JsonValueKind.Undefined)
                {
                    firstObj = item;
                }

                if (MatchesCountryName(item, searchedCountry))
                {
                    return item;
                }
            }
            return firstObj;
        }

        if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.TryGetProperty("data", out JsonElement dataElem) && dataElem.ValueKind == JsonValueKind.Object)
            {
                if (dataElem.TryGetProperty("objects", out JsonElement objectsElem))
                {
                    if (objectsElem.ValueKind == JsonValueKind.Array && objectsElem.GetArrayLength() > 0)
                    {
                        return FindFirstCountryObject(objectsElem, searchedCountry);
                    }

                    if (objectsElem.ValueKind == JsonValueKind.Object)
                    {
                        JsonElement firstPropObj = default;
                        foreach (JsonProperty prop in objectsElem.EnumerateObject())
                        {
                            if (prop.Value.ValueKind != JsonValueKind.Object)
                            {
                                continue;
                            }

                            if (firstPropObj.ValueKind == JsonValueKind.Undefined)
                            {
                                firstPropObj = prop.Value;
                            }

                            if (prop.Name.Equals(searchedCountry, StringComparison.OrdinalIgnoreCase) ||
                                MatchesCountryName(prop.Value, searchedCountry))
                            {
                                return prop.Value;
                            }
                        }

                        if (firstPropObj.ValueKind != JsonValueKind.Undefined)
                        {
                            return firstPropObj;
                        }
                    }
                }

                if (dataElem.TryGetProperty("common", out _) ||
                    dataElem.TryGetProperty("names", out _) ||
                    dataElem.TryGetProperty("name", out _))
                {
                    return dataElem;
                }
            }

            if (element.TryGetProperty("data", out JsonElement dataArr) &&
                dataArr.ValueKind == JsonValueKind.Array &&
                dataArr.GetArrayLength() > 0)
            {
                return FindFirstCountryObject(dataArr, searchedCountry);
            }

            return element;
        }

        return default;
    }

    private static bool MatchesCountryName(JsonElement obj, string searchedCountry)
    {
        string? common = ExtractString(obj, "names", "common")
            ?? ExtractString(obj, "name", "common")
            ?? ExtractString(obj, "common");

        string? official = ExtractString(obj, "names", "official")
            ?? ExtractString(obj, "name", "official")
            ?? ExtractString(obj, "official");

        return (!string.IsNullOrWhiteSpace(common) && common.Contains(searchedCountry, StringComparison.OrdinalIgnoreCase)) ||
               (!string.IsNullOrWhiteSpace(official) && official.Contains(searchedCountry, StringComparison.OrdinalIgnoreCase));
    }

    private static string? ExtractString(JsonElement obj, params string[] path)
    {
        JsonElement current = obj;
        foreach (string segment in path)
        {
            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out current))
            {
                return null;
            }
        }

        return current.ValueKind == JsonValueKind.String ? current.GetString() : null;
    }

    private static string? ExtractFirstStringOrArrayItem(JsonElement obj, string propertyName)
    {
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(propertyName, out JsonElement prop))
        {
            return null;
        }

        if (prop.ValueKind == JsonValueKind.String)
        {
            return prop.GetString();
        }

        if (prop.ValueKind == JsonValueKind.Array && prop.GetArrayLength() > 0)
        {
            JsonElement first = prop[0];
            if (first.ValueKind == JsonValueKind.String)
            {
                return first.GetString();
            }

            if (first.ValueKind == JsonValueKind.Object && first.TryGetProperty("name", out JsonElement nameProp))
            {
                return nameProp.GetString();
            }
        }

        return null;
    }

    private static long? ExtractLong(JsonElement obj, params string[] path)
    {
        JsonElement current = obj;
        foreach (string segment in path)
        {
            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out current))
            {
                return null;
            }
        }

        return current.ValueKind == JsonValueKind.Number && current.TryGetInt64(out long val) ? val : null;
    }
}