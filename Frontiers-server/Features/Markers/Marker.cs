using System.Text.Json.Serialization;

namespace Frontiers_server.Features.Markers;

public sealed class Marker(string id, MarkerPosition position, int fileId, bool isStandard)
{
    public string Id { get; init; } = id;

    public MarkerPosition Position { get; init; } = position;

    [JsonPropertyName("file_id")]
    public int FileId { get; init; } = fileId;

    public bool IsStandard { get; init; } = isStandard;
}

public sealed record MarkerPosition(double Lat, double Lng);
