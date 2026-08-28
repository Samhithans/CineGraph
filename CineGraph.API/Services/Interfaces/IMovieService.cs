using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces
{
    public interface IMovieService
    {
        Task<List<MovieDto>> GetMoviesAsync(int limit = 20, int skip = 0, string? search = null);
        Task<MovieDetailDto?> GetMovieByIdAsync(string id);
    }
}
