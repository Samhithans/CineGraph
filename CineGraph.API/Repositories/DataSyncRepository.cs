using CineGraph.Models.Tmdb;
using CineGraph.Repositories.Interfaces;
using Neo4j.Driver;

namespace CineGraph.Repositories
{
    public class DataSyncRepository : IDataSyncRepository
    {
        private readonly IDriver _driver;

        public DataSyncRepository(IDriver driver)
        {
            _driver = driver;
        }

        public async Task UpsertMovieBatchAsync(List<MovieBatchItem> movies)
        {
            if (!movies.Any()) return;

            // Shape the list into primitive dictionaries for the Neo4j driver
            var payload = movies.Select(m => new Dictionary<string, object>
            {
                ["id"] = m.Id,
                ["title"] = m.Title,
                ["posterUrl"] = m.PosterUrl,
                 ["backdropUrl"] = m.BackdropUrl,
                ["voteAverage"] = m.VoteAverage,
                ["genres"] = m.Genres,
                 ["cast"] = m.Cast.Select(c => new Dictionary<string, object> { ["id"] = c.Id, ["name"] = c.Name, ["profileUrl"] = c.ProfileUrl }).ToList(),
                 ["directors"] = m.Directors.Select(d => new Dictionary<string, object> { ["id"] = d.Id, ["name"] = d.Name, ["profileUrl"] = d.ProfileUrl }).ToList()
            }).ToList();

            const string cypher = @"
                UNWIND $movies AS m
                MERGE (movie:Movie {id: m.id})
                SET movie.title = m.title,
                    movie.posterUrl = m.posterUrl,
                    movie.backdropUrl = m.backdropUrl,
                    movie.voteAverage = m.voteAverage

                FOREACH (genreName IN m.genres |
                    MERGE (g:Genre {name: genreName})
                    MERGE (movie)-[:IN_GENRE]->(g)
                )

                FOREACH (actor IN m.cast |
                    MERGE (p:Person {id: actor.id})
                    SET p.name = actor.name
                                        SET p.name = actor.name,
                                            p.profileUrl = actor.profileUrl
                    MERGE (p)-[:ACTED_IN]->(movie)
                )

                FOREACH (director IN m.directors |
                    MERGE (d:Person {id: director.id})
                    SET d.name = director.name
                                        SET d.name = director.name,
                                            d.profileUrl = director.profileUrl
                    MERGE (d)-[:DIRECTED]->(movie)
                )";

            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(cypher, new { movies = payload });
            });
        }
    }
}