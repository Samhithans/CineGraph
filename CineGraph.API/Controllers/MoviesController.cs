using CineGraph.Models.Dto;
using CineGraph.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MovieDto>>> GetMovies(
            [FromQuery] int limit = 20,
            [FromQuery] int skip = 0,
            [FromQuery] string? search = null)
        {
            var movies = await _movieService.GetMoviesAsync(limit, skip, search);
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieById(string id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
                return NotFound(new { message = $"Movie with ID '{id}' was not found." });

            return Ok(movie);
        }
    }
}
