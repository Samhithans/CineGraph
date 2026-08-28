using CineGraph.Config;
using CineGraph.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CineGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SyncController : ControllerBase
    {
        private readonly IDataSyncService _dataSyncService;
        private readonly TmdbOptions _tmdbOptions;

        public SyncController(IDataSyncService dataSyncService, IOptions<TmdbOptions> tmdbOptions)
        {
            _dataSyncService = dataSyncService;
            _tmdbOptions = tmdbOptions.Value;
        }

        [HttpPost("tmdb")]
        public async Task<IActionResult> TriggerSync(
            [FromQuery] int pages = 5,
            [FromQuery] int topCast = 10,
            [FromHeader(Name = "X-Sync-Key")] string? syncKey = null,
            CancellationToken ct = default)
        {
            // Optional protection for cron job invocation
            //if (!string.IsNullOrEmpty(_tmdbOptions.SyncApiKey) && _tmdbOptions.SyncApiKey != syncKey)
            //{
            //    return Unauthorized(new { message = "Invalid or missing X-Sync-Key header." });
            //}

            var result = await _dataSyncService.SyncPopularMoviesAsync(pages, topCast, ct);

            return Ok(new
            {
                message = "TMDB sync completed successfully.",
                moviesSynced = result.MoviesSynced,
                pagesProcessed = result.PagesProcessed,
                duration = $"{result.Duration.TotalSeconds:F2} seconds"
            });
        }
    }
}