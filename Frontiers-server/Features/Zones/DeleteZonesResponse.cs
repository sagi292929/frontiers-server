namespace Frontiers_server.Features.Zones;

public sealed record DeleteZonesResponse(bool Success, string[] DeletedIds)
{
    public int DeletedCount => DeletedIds.Length;
}
