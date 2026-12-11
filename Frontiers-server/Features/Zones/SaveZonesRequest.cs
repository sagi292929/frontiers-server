using System.ComponentModel.DataAnnotations;

namespace Frontiers_server.Features.Zones;

public sealed class SaveZonesRequest
{
    [Required]
    [MinLength(1)]
    public required SaveZone[] Zones { get; init; }
}

public sealed class SaveZone
{
    [Required]
    public required string Id { get; init; }

    [Required]
    [MinLength(1)]
    public required ZonePosition[] Positions { get; init; }
}

public sealed class ZonePosition
{
    public required double Lat { get; init; }

    public required double Lng { get; init; }
}
