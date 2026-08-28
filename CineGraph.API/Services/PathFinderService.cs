using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;

namespace CineGraph.Services;

public class PathFinderService : IPathFinderService
{
    private readonly IPathFinderRepository _pathFinderRepository;

    public PathFinderService(IPathFinderRepository pathFinderRepository)
    {
        _pathFinderRepository = pathFinderRepository;
    }

    public async Task<PathResultDto?> GetShortestPathAsync(string fromActorId, string toActorId)
    {
        if (string.IsNullOrWhiteSpace(fromActorId))
        {
            throw new ArgumentException("fromActorId must be provided.", nameof(fromActorId));
        }

        if (string.IsNullOrWhiteSpace(toActorId))
        {
            throw new ArgumentException("toActorId must be provided.", nameof(toActorId));
        }

        if (fromActorId == toActorId)
        {
            throw new ArgumentException("fromActorId and toActorId must be different actors.");
        }

        return await _pathFinderRepository.GetShortestPathAsync(fromActorId, toActorId);
    }
}