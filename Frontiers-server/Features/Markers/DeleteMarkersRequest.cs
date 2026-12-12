using System.ComponentModel.DataAnnotations;

namespace Frontiers_server.Features.Markers;

public sealed class DeleteMarkersRequest
{
    [Required]
    [MinLength(1)]
    public required string[] MarkerIds { get; init; }
}
