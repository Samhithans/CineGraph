using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;

namespace CineGraph.Services;

public class RecommendationService : IRecommendationService
{
    private readonly IRecommendationRepository _recommendationRepository;

    public RecommendationService(IRecommendationRepository recommendationRepository)
    {
        _recommendationRepository = recommendationRepository;
    }

    public async Task<List<RecommendationDto>> GetRecommendationsAsync(string movieId)
    {
        if (string.IsNullOrWhiteSpace(movieId))
        {
            throw new ArgumentException("Movie id must be provided.", nameof(movieId));
        }

        return await _recommendationRepository.GetSharedCollaboratorRecommendationsAsync(movieId);
    }
}