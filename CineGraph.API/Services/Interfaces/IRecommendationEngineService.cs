using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces;

public interface IRecommendationEngineService
{
    Task<List<UserRecommendationDto>> GetRecommendationsAsync(string userId);
}
