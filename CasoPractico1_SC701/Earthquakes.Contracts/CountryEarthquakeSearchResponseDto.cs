namespace Earthquakes.Contracts;

public class CountryEarthquakeSearchResponseDto
{
    public string SearchedCountry { get; set; } = string.Empty;
    public CountryInfoDto? Country { get; set; }
    public List<EarthquakeDto> Earthquakes { get; set; } = new();
}