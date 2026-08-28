using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;

namespace CineGraph.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private const int MaxPageSize = 100;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<List<MovieDto>> GetMoviesAsync(int limit = 20, int skip = 0, string? search = null)
        {
            // Guard clauses & bounds enforcement
            var clampedLimit = Math.Clamp(limit, 1, MaxPageSize);
            var clampedSkip = Math.Max(0, skip);
            var cleanSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

            var movies = await _movieRepository.GetMoviesAsync(clampedLimit, clampedSkip, cleanSearch);

            // Project Domain models to DTOs
            return movies.Select(m => new MovieDto(
                m.Id,
                m.Title,
                m.PosterUrl,
                m.BackdropUrl,
                m.VoteAverage
            )).ToList();
        }

        public async Task<MovieDetailDto?> GetMovieByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            return await _movieRepository.GetMovieByIdAsync(id.Trim());
        }
    }
}
