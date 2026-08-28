using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces;

public interface IRecommendationService
{
    Task<List<RecommendationDto>> GetRecommendationsAsync(string movieId);
}