using Earthquakes.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Earthquakes.Data;

public class EarthquakeRepository : IEarthquakeRepository
{
    private readonly EarthquakeDbContext _context;

    public EarthquakeRepository(EarthquakeDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasAnyAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Earthquakes.AsNoTracking().AnyAsync(cancellationToken);
    }

    public async Task<HashSet<string>> GetExistingExternalIdsAsync(CancellationToken cancellationToken = default)
    {
        List<string> ids = await _context.Earthquakes
            .AsNoTracking()
            .Select(e => e.ExternalId)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public async Task AddRangeAsync(IEnumerable<EarthquakeDto> dtos, CancellationToken cancellationToken = default)
    {
        HashSet<string> existingIds = await GetExistingExternalIdsAsync(cancellationToken);

        List<EarthquakeEntity> newEntities = dtos
            .Where(d => !string.IsNullOrWhiteSpace(d.ExternalId) && !existingIds.Contains(d.ExternalId))
            .Select(d => new EarthquakeEntity
            {
                ExternalId = d.ExternalId,
                Title = d.Title,
                Place = d.Place,
                Country = d.Country,
                Magnitude = d.Magnitude,
                EventTimeUtc = d.EventTimeUtc,
                Longitude = d.Longitude,
                Latitude = d.Latitude,
                DepthKm = d.DepthKm,
                DetailUrl = d.DetailUrl,
                CreatedAtUtc = DateTime.UtcNow
            })
            .ToList();

        if (newEntities.Count == 0)
        {
            return;
        }

        await _context.Earthquakes.AddRangeAsync(newEntities, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<EarthquakeDto>> SearchByCountryAsync(string countryName, CancellationToken cancellationToken = default)
    {
        string normalized = countryName.Trim().ToLower();

        return await _context.Earthquakes
            .AsNoTracking()
            .Where(e =>
                e.Country.ToLower().Contains(normalized) ||
                e.Place.ToLower().Contains(normalized))
            .OrderByDescending(e => e.EventTimeUtc)
            .Select(e => new EarthquakeDto
            {
                Id = e.Id,
                ExternalId = e.ExternalId,
                Title = e.Title,
                Place = e.Place,
                Country = e.Country,
                Magnitude = e.Magnitude,
                EventTimeUtc = e.EventTimeUtc,
                Longitude = e.Longitude,
                Latitude = e.Latitude,
                DepthKm = e.DepthKm,
                DetailUrl = e.DetailUrl
            })
            .ToListAsync(cancellationToken);
    }
}