using CineGraph.Models.Domain;
using CineGraph.Models.Dto;

namespace CineGraph.Repositories.Interfaces
{
    public interface IRecommendationRepository
    {
        public Task<List<RecommendationDto>> GetSharedCollaboratorRecommendationsAsync(string movieId);
    }
}
