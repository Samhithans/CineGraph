using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using Neo4j.Driver;

namespace CineGraph.Repositories;

public class RecommendationRepository : IRecommendationRepository
{
    private const string GetSharedCollaboratorRecommendationsQuery = @"
        MATCH (m:Movie {id: $movieId})<-[:ACTED_IN|DIRECTED]-(person:Person)
              -[:ACTED_IN|DIRECTED]->(rec:Movie)
        WHERE rec.id <> $movieId
        WITH rec, collect(DISTINCT person.name) AS sharedPeople, count(DISTINCT person) AS sharedCount
        WHERE sharedCount >= 2
        RETURN rec.id AS movieId, rec.title AS title, rec.posterUrl AS posterUrl,
               rec.voteAverage AS voteAverage, sharedPeople, sharedCount
        ORDER BY sharedCount DESC
        LIMIT 10";

    private readonly IDriver _driver;

    public RecommendationRepository(IDriver driver)
    {
        _driver = driver;
    }

    public async Task<List<RecommendationDto>> GetSharedCollaboratorRecommendationsAsync(string movieId)
    {
        await using var session = _driver.AsyncSession();

        return await session.ExecuteReadAsync(async tx =>
        {
            var cursor = await tx.RunAsync(GetSharedCollaboratorRecommendationsQuery, new { movieId });

            var records = await cursor.ToListAsync();

            return records.Select(record => new RecommendationDto(
                MovieId: record["movieId"].As<string>(),
                Title: record["title"].As<string>(),
                PosterUrl: record["posterUrl"].As<string>(),
                VoteAverage: record["voteAverage"].As<double>(),
                SharedPeople: record["sharedPeople"].As<List<string>>(),
                SharedCount: record["sharedCount"].As<int>()
            )).ToList();
        });
    }
}