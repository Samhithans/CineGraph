using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using Neo4j.Driver;

namespace CineGraph.Repositories;

public class PathFinderRepository : IPathFinderRepository
{
    private const string GetShortestPathQuery = @"
        MATCH path = shortestPath(
          (a:Person {id: $actorAId})-[:ACTED_IN*..6]-(b:Person {id: $actorBId})
        )
        RETURN [node IN nodes(path) | 
                  CASE WHEN node:Person THEN node.name ELSE node.title END
               ] AS pathNames,
               length(path) AS degrees";

    private readonly IDriver _driver;

    public PathFinderRepository(IDriver driver)
    {
        _driver = driver;
    }

    public async Task<PathResultDto?> GetShortestPathAsync(string fromActorId, string toActorId)
    {
        await using var session = _driver.AsyncSession();

        return await session.ExecuteReadAsync(async tx =>
        {
            var cursor = await tx.RunAsync(
                GetShortestPathQuery,
                new { actorAId = fromActorId, actorBId = toActorId });

            var records = await cursor.ToListAsync();

            // No path found within the *..6 bound, or one/both actors don't exist.
            if (records.Count == 0)
            {
                return null;
            }

            var record = records[0];

            return new PathResultDto(
                PathNames: record["pathNames"].As<List<string>>(),
                Degrees: record["degrees"].As<int>()
            );
        });
    }
}