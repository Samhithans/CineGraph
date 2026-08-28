using CineGraph.Models.Domain;
using CineGraph.Models.Dto;

namespace CineGraph.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetMoviesAsync(int limit = 20, int skip = 0, string? search = null);
        Task<MovieDetailDto?> GetMovieByIdAsync(string id);
    }
}
