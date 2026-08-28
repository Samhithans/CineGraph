using CineGraph.Models.Dto;
using CineGraph.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineGraph.Controllers;

[ApiController]
[Route("api/path")]
public class PathFinderController : ControllerBase
{
    private readonly IPathFinderService _pathFinderService;

    public PathFinderController(IPathFinderService pathFinderService)
    {
        _pathFinderService = pathFinderService;
    }

    /// <summary>
    /// Finds the shortest path (degrees of separation) between two actors,
    /// via shared movies, up to 6 hops.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PathResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PathResultDto>> GetShortestPath(
        [FromQuery] string fromActorId,
        [FromQuery] string toActorId)
    {
        if (string.IsNullOrWhiteSpace(fromActorId) || string.IsNullOrWhiteSpace(toActorId))
        {
            return BadRequest("Both fromActorId and toActorId must be provided.");
        }

        if (fromActorId == toActorId)
        {
            return BadRequest("fromActorId and toActorId must be different actors.");
        }

        var result = await _pathFinderService.GetShortestPathAsync(fromActorId, toActorId);

        if (result is null)
        {
            return NotFound($"No path found between '{fromActorId}' and '{toActorId}' within 6 hops.");
        }

        return Ok(result);
    }
}