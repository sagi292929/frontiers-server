using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Frontiers_server.Features.Markers;

public sealed class SaveMarkersRequest
{
    [Required]
    [MinLength(1)]
    public required SaveMarker[] Markers { get; init; }
}

public sealed class SaveMarker
{
    [Required]
    public required string Id { get; init; }

    [Required]
    public required MarkerPosition Position { get; init; }

    public bool IsStandard { get; init; }

    [JsonPropertyName("file_id")]
    public int FileId { get; init; }
}
