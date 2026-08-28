using CineGraph.Models.Dto;

namespace CineGraph.Repositories.Interfaces;

public interface IPathFinderRepository
{
    /// <summary>
    /// Finds the shortest path (up to 6 hops) between two actors via shared
    /// ACTED_IN relationships. Returns null if no path exists within the bound.
    /// </summary>
    Task<PathResultDto?> GetShortestPathAsync(string fromActorId, string toActorId);
}