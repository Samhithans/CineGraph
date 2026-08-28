using CineGraph.Models.Dto;
using CineGraph.Models.Raw;
using CineGraph.Repositories.Interfaces;
using Neo4j.Driver;

namespace CineGraph.Repositories;

public class PersonRepository : IPersonRepository
{
    private const string GetByIdQuery = @"
        MATCH (p:Person {id: $personId})
        RETURN p.id AS id, p.name AS name, coalesce(p.profileUrl, '') AS profileUrl";

    private const string SearchByNameQuery = @"
        MATCH (p:Person)
        WHERE toLower(p.name) CONTAINS toLower($search)
        RETURN p.id AS id, p.name AS name, coalesce(p.profileUrl, '') AS profileUrl
        ORDER BY p.name
        LIMIT $limit";

    private const string GetEgoNetworkRawQuery = @"
        MATCH (center:Person {id: $personId})
        OPTIONAL MATCH (center)-[:ACTED_IN|DIRECTED]->(m:Movie)<-[:ACTED_IN|DIRECTED]-(collaborator:Person)
        WHERE collaborator.id <> center.id
        WITH center, collaborator, count(DISTINCT m) AS collabCount
         RETURN center.id AS centerId, center.name AS centerName,
             coalesce(center.profileUrl, '') AS centerProfileUrl,
             collect(DISTINCT {id: collaborator.id, name: collaborator.name,
                         profileUrl: coalesce(collaborator.profileUrl, ''), weight: collabCount}) AS collaborators";

    private readonly IDriver _driver;

    public PersonRepository(IDriver driver)
    {
        _driver = driver;
    }

    public async Task<PersonDto?> GetByIdAsync(string personId)
    {
        await using var session = _driver.AsyncSession();

        return await session.ExecuteReadAsync(async tx =>
        {
            var cursor = await tx.RunAsync(GetByIdQuery, new { personId });
            var records = await cursor.ToListAsync();

            if (records.Count == 0)
            {
                return null;
            }

            var record = records[0];
            return new PersonDto(
                Id: record["id"].As<string>(),
                Name: record["name"].As<string>(),
                ProfileUrl: record["profileUrl"].As<string>()
            );
        });
    }

    public async Task<List<PersonDto>> SearchByNameAsync(string search, int limit = 20)
    {
        await using var session = _driver.AsyncSession();

        return await session.ExecuteReadAsync(async tx =>
        {
            var cursor = await tx.RunAsync(SearchByNameQuery, new { search, limit });
            var records = await cursor.ToListAsync();

            return records.Select(record => new PersonDto(
                Id: record["id"].As<string>(),
                Name: record["name"].As<string>(),
                ProfileUrl: record["profileUrl"].As<string>()
            )).ToList();
        });
    }

    public async Task<PersonNetworkRaw?> GetEgoNetworkRawAsync(string personId)
    {
        await using var session = _driver.AsyncSession();

        return await session.ExecuteReadAsync(async tx =>
        {
            var cursor = await tx.RunAsync(GetEgoNetworkRawQuery, new { personId });
            var records = await cursor.ToListAsync();

            if (records.Count == 0)
            {
                return null;
            }

            var record = records[0];

            var rawCollaborators = record["collaborators"].As<List<Dictionary<string, object>>>();

            var collaborators = rawCollaborators
                .Where(c => c["id"] is not null)
                .Select(c => new CollaboratorRaw(
                    Id: (string)c["id"],
                    Name: (string)c["name"],
                    ProfileUrl: (string)c["profileUrl"],
                    Weight: Convert.ToInt32(c["weight"])
                ))
                .ToList();

            return new PersonNetworkRaw(
                CenterId: record["centerId"].As<string>(),
                CenterName: record["centerName"].As<string>(),
                CenterProfileUrl: record["centerProfileUrl"].As<string>(),
                Collaborators: collaborators
            );
        });
    }
}