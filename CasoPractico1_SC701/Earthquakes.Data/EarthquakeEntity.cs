using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Earthquakes.Data;

[Table("Earthquakes")]
public class EarthquakeEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ExternalId { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Place { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Country { get; set; } = string.Empty;

    [Column(TypeName = "decimal(4,2)")]
    public decimal Magnitude { get; set; }

    public DateTime EventTimeUtc { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Longitude { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Latitude { get; set; }

    [Column(TypeName = "decimal(8,2)")]
    public decimal DepthKm { get; set; }

    [MaxLength(500)]
    public string? DetailUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
} 