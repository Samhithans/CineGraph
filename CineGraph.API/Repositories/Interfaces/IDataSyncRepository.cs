using CineGraph.Models.Tmdb;

namespace CineGraph.Repositories.Interfaces
{
    public interface IDataSyncRepository
    {
        Task UpsertMovieBatchAsync(List<MovieBatchItem> movies);
    }
}
