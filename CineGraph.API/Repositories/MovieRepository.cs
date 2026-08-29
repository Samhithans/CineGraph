using CineGraph.Models.Domain;
using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using Neo4j.Driver;

namespace CineGraph.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly IDriver _driver;

        public MovieRepository(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Movie>> GetMoviesAsync(int limit = 20, int skip = 0, string? search = null)
        {
            const string cypher = @"
                MATCH (m:Movie)
                WHERE $search IS NULL OR toLower(m.title) CONTAINS toLower($search)
                RETURN m.id AS id, 
                       m.title AS title, 
                       coalesce(m.posterUrl, '') AS posterUrl, 
                       coalesce(m.backdropUrl, '') AS backdropUrl,
                       coalesce(m.voteAverage, 0.0) AS voteAverage
                ORDER BY m.voteAverage DESC
                SKIP $skip
                LIMIT $limit";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(cypher, new { limit, skip, search });
                var records = await cursor.ToListAsync();

                return records.Select(r => new Movie(
                    r["id"].As<string>(),
                    r["title"].As<string>(),
                    r["posterUrl"].As<string>(),
                    r["backdropUrl"].As<string>(),
                    r["voteAverage"].As<double>()
                )).ToList();
            });
        }

        public async Task<MovieDetailDto?> GetMovieByIdAsync(string id)
        {
            const string cypher = @"
                MATCH (m:Movie {id: $id})
                OPTIONAL MATCH (actor:Person)-[:ACTED_IN]->(m)
                OPTIONAL MATCH (director:Person)-[:DIRECTED]->(m)
                OPTIONAL MATCH (m)-[:IN_GENRE]->(g:Genre)
                RETURN m.id AS id,
                       m.title AS title,
                       coalesce(m.posterUrl, '') AS posterUrl,
                       coalesce(m.backdropUrl, '') AS backdropUrl,
                       coalesce(m.voteAverage, 0.0) AS voteAverage,
                       [a IN collect(DISTINCT actor) WHERE a IS NOT NULL | {id: a.id, name: a.name, profileUrl: coalesce(a.profileUrl, '')}] AS cast,
                       [d IN collect(DISTINCT director) WHERE d IS NOT NULL | {id: d.id, name: d.name, profileUrl: coalesce(d.profileUrl, '')}] AS directors,
                       [genre IN collect(DISTINCT g.name) WHERE genre IS NOT NULL] AS genres";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(cypher, new { id });
                var records = await cursor.ToListAsync();
                var record = records.FirstOrDefault();

                if (record == null)
                    return null;

                var castList = record["cast"].As<List<IDictionary<string, object>>>()
                    .Select(a => new MoviePersonDto(a["id"].ToString()!, a["name"].ToString()!, a["profileUrl"].ToString()!))
                    .ToList();

                var directorList = record["directors"].As<List<IDictionary<string, object>>>()
                    .Select(d => new MoviePersonDto(d["id"].ToString()!, d["name"].ToString()!, d["profileUrl"].ToString()!))
                    .ToList();

                var genreList = record["genres"].As<List<string>>();

                return new MovieDetailDto(
                    record["id"].As<string>(),
                    record["title"].As<string>(),
                    record["posterUrl"].As<string>(),
                    record["backdropUrl"].As<string>(),
                    record["voteAverage"].As<double>(),
                    castList,
                    directorList,
                    genreList
                );
            });
        }
    }
}