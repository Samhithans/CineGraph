using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;

namespace CineGraph.Services;

public class RecommendationEngineService : IRecommendationEngineService
{
    private readonly IUserRepository _userRepository;

    public RecommendationEngineService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<List<UserRecommendationDto>> GetRecommendationsAsync(string userId)
        => _userRepository.GetRecommendationsAsync(userId);
}
