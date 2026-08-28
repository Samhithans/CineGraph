using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces;

public interface IPersonService
{
    Task<PersonDto?> GetByIdAsync(string personId);

    /// <summary>
    /// Searches people by (partial, case-insensitive) name — used to resolve
    /// a typed name into an id for the shortest-path feature.
    /// </summary>
    Task<List<PersonDto>> SearchByNameAsync(string search);

    /// <summary>
    /// Builds the ego network for a person, shaped as nodes/links for the
    /// frontend graph visualization.
    /// </summary>
    Task<GraphResponseDto?> GetEgoNetworkAsync(string personId);
}