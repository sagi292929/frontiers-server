using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Frontiers_server.Features.Zones;

[ApiController]
[Route("api/zones")]
public sealed class ZonesController : ControllerBase
{
    private readonly IMongoCollection<SaveZone> _zonesCollection;

    public ZonesController(IMongoDatabase database)
    {
        _zonesCollection = database.GetCollection<SaveZone>("ZonesCollection");
    }

    [HttpGet]
    [ProducesResponseType<ZonesResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ZonesResponse>> GetZones(CancellationToken cancellationToken)
    {
        var zones = await _zonesCollection.Find(FilterDefinition<SaveZone>.Empty)
            .ToListAsync(cancellationToken);

        return Ok(new ZonesResponse([.. zones]));
    }

    [HttpPost]
    [ProducesResponseType<SaveZonesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SaveZonesResponse>> SaveZones(
        SaveZonesRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Zones.Any(zone => zone is null || zone.Positions.Any(position => position is null)))
        {
            ModelState.AddModelError(nameof(request.Zones), "Zones and positions must not contain null entries.");
            return ValidationProblem(ModelState);
        }

        foreach (var zone in request.Zones)
        {
            await _zonesCollection.InsertOneAsync(zone, cancellationToken: cancellationToken);
        }

        return Ok(new SaveZonesResponse(true, request.Zones.Length));
    }

    [HttpDelete]
    [ProducesResponseType<DeleteZonesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DeleteZonesResponse>> DeleteZones(
        DeleteZonesRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ZoneIds.Any(string.IsNullOrWhiteSpace))
        {
            ModelState.AddModelError(nameof(request.ZoneIds), "Zone IDs must not be empty.");
            return ValidationProblem(ModelState);
        }

        var deletedIds = new List<string>();
        foreach (var id in request.ZoneIds.Distinct(StringComparer.Ordinal))
        {
            var result = await _zonesCollection.DeleteOneAsync(
                zone => zone.Id == id,
                cancellationToken);

            if (result.DeletedCount > 0)
            {
                deletedIds.Add(id);
            }
        }

        return Ok(new DeleteZonesResponse(true, [.. deletedIds]));
    }
}

public sealed record ZonesResponse(SaveZone[] Zones);
