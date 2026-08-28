using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces;

public interface IPathFinderService
{
    Task<PathResultDto?> GetShortestPathAsync(string fromActorId, string toActorId);
}