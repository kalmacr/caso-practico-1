using Earthquakes.Contracts;

namespace CasoPractico1_SC701.Models;

public class EarthquakeSearchViewModel
{
    public string? Country { get; set; }
    public CountryInfoDto? CountryInfo { get; set; }
    public List<EarthquakeDto> Earthquakes { get; set; } = new();
    public bool HasSearched { get; set; }
    public string? ErrorMessage { get; set; }
}
