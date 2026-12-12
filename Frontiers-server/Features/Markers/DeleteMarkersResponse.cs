namespace Frontiers_server.Features.Markers;

public sealed record DeleteMarkersResponse(bool Success, string[] DeletedIds)
{
    public int DeletedCount => DeletedIds.Length;
}
