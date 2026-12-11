namespace Frontiers_server.Features.Zones;

public sealed class Zone(string id, string color, double[][] positions)
{
    public string Id { get; init; } = id;

    public string Color { get; init; } = color;

    public double[][] Positions { get; init; } = positions;
}
