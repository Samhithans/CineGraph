namespace CineGraph.Services.Interfaces
{
    public record SyncResult(int MoviesSynced, int PagesProcessed, TimeSpan Duration);

    public interface IDataSyncService
    {
        Task<SyncResult> SyncPopularMoviesAsync(int pagesToFetch = 5, int topCastLimit = 10, CancellationToken ct = default);
    }
}
