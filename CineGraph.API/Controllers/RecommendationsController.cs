using CineGraph.Models.Dto;
using CineGraph.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineGraph.Controllers;

[ApiController]
[Route("api/movies")]
public class RecommendationsController : ControllerBase
{
    private readonly IRecommendationService _recommendationService;

    public RecommendationsController(IRecommendationService recommendationService)
    {
        _recommendationService = recommendationService;
    }

    /// <summary>
    /// Returns movies that share 2+ cast/crew members with the given movie,
    /// ranked by number of shared collaborators.
    /// </summary>
    [HttpGet("{id}/recommendations")]
    [ProducesResponseType(typeof(List<RecommendationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<RecommendationDto>>> GetRecommendations(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest("Movie id must be provided.");
        }

        var recommendations = await _recommendationService.GetRecommendationsAsync(id);
        return Ok(recommendations);
    }
}