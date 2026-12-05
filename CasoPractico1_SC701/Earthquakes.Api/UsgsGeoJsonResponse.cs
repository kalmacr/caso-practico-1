using System.Text.Json.Serialization;

namespace Earthquakes.Api;

public class UsgsGeoJsonResponse
{
    [JsonPropertyName("features")]
    public List<UsgsFeature> Features { get; set; } = new();
}

public class UsgsFeature
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("properties")]
    public UsgsProperties? Properties { get; set; }

    [JsonPropertyName("geometry")]
    public UsgsGeometry? Geometry { get; set; }
}

public class UsgsProperties
{
    [JsonPropertyName("mag")]
    public decimal? Mag { get; set; }

    [JsonPropertyName("place")]
    public string? Place { get; set; }

    [JsonPropertyName("time")]
    public long? Time { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class UsgsGeometry
{
    [JsonPropertyName("coordinates")]
    public List<decimal>? Coordinates { get; set; }
}