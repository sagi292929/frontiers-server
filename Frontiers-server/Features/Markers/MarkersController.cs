using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Frontiers_server.Features.Markers;

[ApiController]
[Route("api/markers")]
public sealed class MarkersController : ControllerBase
{
    private readonly IMongoCollection<SaveMarker> _markersCollection;

    public MarkersController(IMongoDatabase database)
    {
        _markersCollection = database.GetCollection<SaveMarker>("MarkersCollection");
    }

    [HttpGet]
    [ProducesResponseType<MarkersResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<MarkersResponse>> GetMarkers(CancellationToken cancellationToken)
    {
        var markers = await _markersCollection.Find(FilterDefinition<SaveMarker>.Empty)
            .ToListAsync(cancellationToken);

        return Ok(new MarkersResponse([
            .. markers.Select(marker => new Marker(marker.Id, marker.Position, marker.FileId, marker.IsStandard))
        ]));
    }

    [HttpPost]
    [ProducesResponseType<SaveMarkersResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SaveMarkersResponse>> SaveMarkers(
        SaveMarkersRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Markers.Any(marker => marker is null || marker.Position is null))
        {
            ModelState.AddModelError(nameof(request.Markers), "Markers and positions must not contain null entries.");
            return ValidationProblem(ModelState);
        }

        foreach (var marker in request.Markers)
        {
            await _markersCollection.InsertOneAsync(marker, cancellationToken: cancellationToken);
        }

        return Ok(new SaveMarkersResponse(true, request.Markers.Length));
    }

    [HttpDelete]
    [ProducesResponseType<DeleteMarkersResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DeleteMarkersResponse>> DeleteMarkers(
        DeleteMarkersRequest request,
        CancellationToken cancellationToken)
    {
        if (request.MarkerIds.Any(string.IsNullOrWhiteSpace))
        {
            ModelState.AddModelError(nameof(request.MarkerIds), "Marker IDs must not be empty.");
            return ValidationProblem(ModelState);
        }

        var deletedIds = new List<string>();
        foreach (var id in request.MarkerIds.Distinct(StringComparer.Ordinal))
        {
            var result = await _markersCollection.DeleteOneAsync(
                marker => marker.Id == id,
                cancellationToken);

            if (result.DeletedCount > 0)
            {
                deletedIds.Add(id);
            }
        }

        return Ok(new DeleteMarkersResponse(true, [.. deletedIds]));
    }
}
