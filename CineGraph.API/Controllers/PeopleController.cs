using CineGraph.Models.Dto;
using CineGraph.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineGraph.Controllers;

[ApiController]
[Route("api/people")]
public class PeopleController : ControllerBase
{
    private readonly IPersonService _personService;

    public PeopleController(IPersonService personService)
    {
        _personService = personService;
    }

    /// <summary>
    /// Searches people by (partial, case-insensitive) name. Used by the
    /// frontend to resolve a typed name into an id, e.g. for the
    /// shortest-path feature. Requires at least 2 characters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<PersonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<PersonDto>>> Search([FromQuery] string search)
    {
        if (string.IsNullOrWhiteSpace(search) || search.Trim().Length < 2)
        {
            return BadRequest("Query parameter 'search' must be at least 2 characters.");
        }

        var results = await _personService.SearchByNameAsync(search);
        return Ok(results);
    }

    /// <summary>
    /// Returns basic details for a single person.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonDto>> GetById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest("Person id must be provided.");
        }

        var person = await _personService.GetByIdAsync(id);

        if (person is null)
        {
            return NotFound($"No person found with id '{id}'.");
        }

        return Ok(person);
    }

    /// <summary>
    /// Returns the person's ego network (direct collaborators), shaped as
    /// graph nodes/links for the frontend visualization.
    /// </summary>
    [HttpGet("{id}/network")]
    [ProducesResponseType(typeof(GraphResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GraphResponseDto>> GetNetwork(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest("Person id must be provided.");
        }

        var network = await _personService.GetEgoNetworkAsync(id);

        if (network is null)
        {
            return NotFound($"No person found with id '{id}'.");
        }

        return Ok(network);
    }
}