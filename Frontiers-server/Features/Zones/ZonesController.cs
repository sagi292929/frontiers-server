using Microsoft.AspNetCore.Mvc;

namespace Frontiers_server.Features.Zones;

[ApiController]
[Route("api/zones")]
public sealed class ZonesController : ControllerBase
{
    private static readonly Lock ZonesLock = new();
    private static readonly List<Zone> MockZones =
    [
        new Zone(
            "zone-mock-1",
            "#16a34a",
            [
                [32.09, 34.77],
                [32.09, 34.82],
                [32.05, 34.82],
                [32.05, 34.77]
            ]),
        new Zone(
            "zone-mock-2",
            "#dc2626",
            [
                [31.79, 35.19],
                [31.79, 35.24],
                [31.75, 35.25],
                [31.74, 35.2]
            ]),
        new Zone(
            "zone-mock-3",
            "#9333ea",
            [
                [32.83, 34.97],
                [32.84, 35.03],
                [32.8, 35.05],
                [32.78, 34.99],
                [32.79, 34.95]
            ])
    ];

    [HttpGet]
    [ProducesResponseType<ZonesResponse>(StatusCodes.Status200OK)]
    public ActionResult<ZonesResponse> GetZones()
    {
        lock (ZonesLock)
        {
            return Ok(new ZonesResponse([.. MockZones]));
        }
    }

    [HttpPost]
    [ProducesResponseType<SaveZonesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<SaveZonesResponse> SaveZones(SaveZonesRequest request)
    {
        if (request.Zones.Any(zone => zone is null || zone.Positions.Any(position => position is null)))
        {
            ModelState.AddModelError(nameof(request.Zones), "Zones and positions must not contain null entries.");
            return ValidationProblem(ModelState);
        }

        return Ok(new SaveZonesResponse(true, request.Zones.Length));
    }

    [HttpDelete]
    [ProducesResponseType<DeleteZonesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<DeleteZonesResponse> DeleteZones(DeleteZonesRequest request)
    {
        if (request.ZoneIds.Any(string.IsNullOrWhiteSpace))
        {
            ModelState.AddModelError(nameof(request.ZoneIds), "Zone IDs must not be empty.");
            return ValidationProblem(ModelState);
        }

        string[] deletedIds;
        lock (ZonesLock)
        {
            deletedIds =
            [
                .. request.ZoneIds
                    .Distinct()
                    .Where(id => MockZones.Exists(zone => zone.Id == id))
            ];
        }

        return Ok(new DeleteZonesResponse(true, deletedIds));
    }
}

public sealed record ZonesResponse(Zone[] Zones);
