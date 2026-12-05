using System.Net.Http.Json;
using CasoPractico1_SC701.Models;
using Earthquakes.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CasoPractico1_SC701.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IHttpClientFactory httpClientFactory, ILogger<HomeController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? country, CancellationToken cancellationToken = default)
    {
        EarthquakeSearchViewModel model = new()
        {
            Country = country?.Trim()
        };

        if (string.IsNullOrWhiteSpace(model.Country))
        {
            return View(model);
        }

        model.HasSearched = true;

        try
        {
            HttpClient client = _httpClientFactory.CreateClient("EarthquakesApi");
            string endpoint = $"api/Earthquakes/by-country?country={Uri.EscapeDataString(model.Country)}";

            EarthquakeByCountryResponse? apiResponse =
                await client.GetFromJsonAsync<EarthquakeByCountryResponse>(endpoint, cancellationToken);

            if (apiResponse is null)
            {
                model.ErrorMessage = "No se obtuvo respuesta válida del servicio de sismos.";
                return View(model);
            }

            model.CountryInfo = apiResponse.Country;
            model.Earthquakes = apiResponse.Earthquakes ?? new List<EarthquakeDto>();

            if (model.CountryInfo is null && model.Earthquakes.Count == 0)
            {
                model.ErrorMessage = $"No se encontraron datos de país ni sismos para \"{model.Country}\".";
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error al consultar Earthquakes.Api para '{Country}'.", model.Country);
            model.ErrorMessage = "No fue posible conectar con Earthquakes.Api. Verifica que el servicio esté en ejecución.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al procesar la búsqueda de '{Country}'.", model.Country);
            model.ErrorMessage = "Ocurrió un error al procesar la consulta.";
        }

        return View(model);
    }

    private sealed class EarthquakeByCountryResponse
    {
        public string? SearchedCountry { get; set; }
        public CountryInfoDto? Country { get; set; }
        public List<EarthquakeDto>? Earthquakes { get; set; }
    }
}