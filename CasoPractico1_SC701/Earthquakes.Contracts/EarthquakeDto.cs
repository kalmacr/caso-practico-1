namespace Earthquakes.Contracts;

public class EarthquakeDto
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Place { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal Magnitude { get; set; }
    public DateTime EventTimeUtc { get; set; }
    public decimal Longitude { get; set; }
    public decimal Latitude { get; set; }
    public decimal DepthKm { get; set; }
    public string? DetailUrl { get; set; }
}