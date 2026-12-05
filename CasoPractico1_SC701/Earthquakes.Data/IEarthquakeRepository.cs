using Earthquakes.Contracts;

namespace Earthquakes.Data;

public interface IEarthquakeRepository
{
    Task<bool> HasAnyAsync(CancellationToken cancellationToken = default);
    Task<HashSet<string>> GetExistingExternalIdsAsync(CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<EarthquakeDto> dtos, CancellationToken cancellationToken = default);
    Task<List<EarthquakeDto>> SearchByCountryAsync(string countryName, CancellationToken cancellationToken = default);
}

