using CineGraph.Models.Dto;
using CineGraph.Models.Raw;

namespace CineGraph.Repositories.Interfaces;

public interface IPersonRepository
{
    /// <summary>
    /// Returns basic details for a single person, or null if no person with
    /// that id exists.
    /// </summary>
    Task<PersonDto?> GetByIdAsync(string personId);

    /// <summary>
    /// Case-insensitive partial name search, used by the frontend to resolve
    /// a typed actor name into an id (e.g. for the shortest-path feature).
    /// Returns at most <paramref name="limit"/> matches, ordered by name.
    /// </summary>
    Task<List<PersonDto>> SearchByNameAsync(string search, int limit = 20);

    /// <summary>
    /// Returns the raw ego-network data for a person: the center person plus
    /// each distinct collaborator and how many movies they share. Shaping
    /// this into a GraphResponseDto (nodes/links) is the Service layer's job.
    /// </summary>
    Task<PersonNetworkRaw?> GetEgoNetworkRawAsync(string personId);
}