using CineGraph.Config;
using CineGraph.Models.Tmdb;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace CineGraph.Services
{
    public class DataSyncService : IDataSyncService
    {
        private readonly HttpClient _httpClient;
        private readonly IDataSyncRepository _syncRepository;
        private readonly TmdbOptions _options;
        private readonly ILogger<DataSyncService> _logger;

        public DataSyncService(
            HttpClient httpClient,
            IDataSyncRepository syncRepository,
            IOptions<TmdbOptions> options,
            ILogger<DataSyncService> logger)
        {
            _httpClient = httpClient;
            _syncRepository = syncRepository;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<SyncResult> SyncPopularMoviesAsync(int pagesToFetch = 5, int topCastLimit = 10, CancellationToken ct = default)
        {
            var stopwatch = Stopwatch.StartNew();
            var totalSynced = 0;

            for (int page = 1; page <= pagesToFetch; page++)
            {
                ct.ThrowIfCancellationRequested();
                _logger.LogInformation("Fetching discover page {Page} from TMDB...", page);

                var discoverUrl = $"{_options.BaseUrl}/discover/movie?api_key={_options.ApiKey}&sort_by=popularity.desc&vote_count.gte=100&page={page}";
                var discoverResponse = await _httpClient.GetFromJsonAsync<TmdbDiscoverResponse>(discoverUrl, ct);

                if (discoverResponse?.Results == null || !discoverResponse.Results.Any())
                    break;

                var movieBatch = new List<MovieBatchItem>();

                // Fetch details + credits for each movie in parallel
                var tasks = discoverResponse.Results.Select(async item =>
                {
                    try
                    {
                        var detailUrl = $"{_options.BaseUrl}/movie/{item.Id}?api_key={_options.ApiKey}&append_to_response=credits";
                        return await _httpClient.GetFromJsonAsync<TmdbMovieDetail>(detailUrl, ct);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to fetch details for movie ID {Id}", item.Id);
                        return null;
                    }
                });

                var movieDetails = await Task.WhenAll(tasks);

                foreach (var detail in movieDetails.Where(d => d != null))
                {
                    var posterUrl = !string.IsNullOrEmpty(detail!.PosterPath)
                        ? $"{_options.ImageBaseUrl}{detail.PosterPath}"
                        : string.Empty;
                    var backdropUrl = !string.IsNullOrEmpty(detail.BackdropPath)
                        ? $"{_options.ImageBaseUrl}{detail.BackdropPath}"
                        : string.Empty;

                    var genres = detail.Genres?.Select(g => g.Name).ToList() ?? new List<string>();

                    var cast = detail.Credits?.Cast?
                        .OrderBy(c => c.Order)
                        .Take(topCastLimit)
                        .Select(c => new PersonItem(c.Id.ToString(), c.Name, ToImageUrl(c.ProfilePath)))
                        .ToList() ?? new List<PersonItem>();

                    var directors = detail.Credits?.Crew?
                        .Where(c => c.Job.Equals("Director", StringComparison.OrdinalIgnoreCase))
                        .Select(d => new PersonItem(d.Id.ToString(), d.Name, ToImageUrl(d.ProfilePath)))
                        .ToList() ?? new List<PersonItem>();

                    movieBatch.Add(new MovieBatchItem(
                        detail.Id.ToString(),
                        detail.Title,
                        posterUrl,
                        backdropUrl,
                        detail.VoteAverage,
                        genres,
                        cast,
                        directors
                    ));
                }

                // Batch upsert to Neo4j
                await _syncRepository.UpsertMovieBatchAsync(movieBatch);
                totalSynced += movieBatch.Count;
            }

            stopwatch.Stop();
            return new SyncResult(totalSynced, pagesToFetch, stopwatch.Elapsed);
        }

        private string ToImageUrl(string? path) =>
            !string.IsNullOrEmpty(path) ? $"{_options.ImageBaseUrl}{path}" : string.Empty;
    }
}