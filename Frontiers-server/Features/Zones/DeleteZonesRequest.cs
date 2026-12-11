using System.ComponentModel.DataAnnotations;

namespace Frontiers_server.Features.Zones;

public sealed class DeleteZonesRequest
{
    [Required]
    [MinLength(1)]
    public required string[] ZoneIds { get; init; }
}
