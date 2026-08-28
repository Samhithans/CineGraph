using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;

namespace CineGraph.Services;

public class PersonService : IPersonService
{
    private const string PersonLabel = "Person";
    private const int MinSearchLength = 2;

    private readonly IPersonRepository _personRepository;

    public PersonService(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<PersonDto?> GetByIdAsync(string personId)
    {
        if (string.IsNullOrWhiteSpace(personId))
        {
            throw new ArgumentException("Person id must be provided.", nameof(personId));
        }

        return await _personRepository.GetByIdAsync(personId);
    }

    public async Task<List<PersonDto>> SearchByNameAsync(string search)
    {
        if (string.IsNullOrWhiteSpace(search) || search.Trim().Length < MinSearchLength)
        {
            throw new ArgumentException(
                $"Search term must be at least {MinSearchLength} characters.", nameof(search));
        }

        return await _personRepository.SearchByNameAsync(search.Trim());
    }

    public async Task<GraphResponseDto?> GetEgoNetworkAsync(string personId)
    {
        if (string.IsNullOrWhiteSpace(personId))
        {
            throw new ArgumentException("Person id must be provided.", nameof(personId));
        }

        var raw = await _personRepository.GetEgoNetworkRawAsync(personId);

        if (raw is null)
        {
            return null;
        }

        var nodes = new List<GraphNode>
        {
            new(raw.CenterId, raw.CenterName, PersonLabel, raw.CenterProfileUrl)
        };

        nodes.AddRange(raw.Collaborators.Select(c =>
            new GraphNode(c.Id, c.Name, PersonLabel, c.ProfileUrl)));

        var links = raw.Collaborators
            .Select(c => new GraphLink(
                Source: raw.CenterId,
                Target: c.Id,
                Weight: c.Weight))
            .ToList();

        return new GraphResponseDto(nodes, links);
    }
}