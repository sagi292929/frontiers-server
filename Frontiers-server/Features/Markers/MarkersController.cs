using Microsoft.AspNetCore.Mvc;

namespace Frontiers_server.Features.Markers;

[ApiController]
[Route("api/markers")]
public sealed class MarkersController : ControllerBase
{
    private static readonly Lock MarkersLock = new();
    private static readonly List<Marker> MockMarkers =
    [
        new Marker("84fb3073d7bda2a002f196007fb4ea1d", new MarkerPosition(32.37749, 34.94502), 1, true),
        new Marker("marker-mock-2", new MarkerPosition(32.40763, 35.02192), 2, true),
        new Marker("marker-mock-3", new MarkerPosition(32.3914, 35.25262), 3, true)
    ];

    [HttpGet]
    [ProducesResponseType<MarkersResponse>(StatusCodes.Status200OK)]
    public ActionResult<MarkersResponse> GetMarkers()
    {
        lock (MarkersLock)
        {
            return Ok(new MarkersResponse([.. MockMarkers]));
        }
    }

    [HttpPost]
    [ProducesResponseType<SaveMarkersResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<SaveMarkersResponse> SaveMarkers(SaveMarkersRequest request)
    {
        if (request.Markers.Any(marker => marker is null || marker.Position is null))
        {
            ModelState.AddModelError(nameof(request.Markers), "Markers and positions must not contain null entries.");
            return ValidationProblem(ModelState);
        }

        return Ok(new SaveMarkersResponse(true, request.Markers.Length));
    }

    [HttpDelete]
    [ProducesResponseType<DeleteMarkersResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<DeleteMarkersResponse> DeleteMarkers(DeleteMarkersRequest request)
    {
        if (request.MarkerIds.Any(string.IsNullOrWhiteSpace))
        {
            ModelState.AddModelError(nameof(request.MarkerIds), "Marker IDs must not be empty.");
            return ValidationProblem(ModelState);
        }

        string[] deletedIds;
        lock (MarkersLock)
        {
            deletedIds =
            [
                .. request.MarkerIds
                    .Distinct()
                    .Where(id => MockMarkers.Exists(marker => marker.Id == id))
            ];
            MockMarkers.RemoveAll(marker => deletedIds.Contains(marker.Id));
        }

        return Ok(new DeleteMarkersResponse(true, deletedIds));
    }
}
