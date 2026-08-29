using CineGraph.Models.Domain;
using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using Neo4j.Driver;

namespace CineGraph.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDriver _driver;

    public UserRepository(IDriver driver)
    {
        _driver = driver;
    }

    public async Task<User?> GetByIdAsync(string userId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})
            RETURN u.id AS id, u.email AS email, u.passwordHash AS passwordHash,
                   u.displayName AS displayName, u.createdAt AS createdAt";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var record = (await tx.RunAsync(cypher, new { userId })).FirstOrDefaultAsync();
            var result = await record;
            if (result == null) return null;

            return new User(
                result["id"].As<string>(),
                result["email"].As<string>(),
                result["passwordHash"].As<string>(),
                result["displayName"].As<string>(),
                result["createdAt"].As<ZonedDateTime>()
            );
        });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string cypher = @"
            MATCH (u:User {email: $email})
            RETURN u.id AS id, u.email AS email, u.passwordHash AS passwordHash,
                   u.displayName AS displayName, u.createdAt AS createdAt";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var record = (await tx.RunAsync(cypher, new { email })).FirstOrDefaultAsync();
            var result = await record;
            if (result == null) return null;

            return new User(
                result["id"].As<string>(),
                result["email"].As<string>(),
                result["passwordHash"].As<string>(),
                result["displayName"].As<string>(),
                result["createdAt"].As<ZonedDateTime>()
            );
        });
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        const string cypher = @"MATCH (u:User {email: $email}) RETURN count(u) > 0 AS exists";
        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { email });
            var record = await result.FirstAsync();
            return record["exists"].As<bool>();
        });
    }

    public async Task<User> CreateAsync(User user)
    {
        const string cypher = @"
            CREATE (u:User {
                id: $id,
                email: $email,
                passwordHash: $passwordHash,
                displayName: $displayName,
                createdAt: datetime($createdAt)
            })
            RETURN u";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteWriteAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new
            {
                id = user.Id,
                email = user.Email,
                passwordHash = user.PasswordHash,
                displayName = user.DisplayName,
                createdAt = user.CreatedAt
            });

            await result.ConsumeAsync();
            return user;
        });
    }

    public async Task UpdateAsync(User user)
    {
        const string cypher = @"
            MATCH (u:User {id: $id})
            SET u.email = $email,
                u.passwordHash = $passwordHash,
                u.displayName = $displayName,
                u.createdAt = datetime($createdAt)";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx =>
        {
            await tx.RunAsync(cypher, new
            {
                id = user.Id,
                email = user.Email,
                passwordHash = user.PasswordHash,
                displayName = user.DisplayName,
                createdAt = user.CreatedAt
            });
        });
    }

    public async Task<List<MovieDto>> GetWatchedMoviesAsync(string userId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[:WATCHED]->(m:Movie)
            RETURN m.id AS id, m.title AS title, coalesce(m.posterUrl, '') AS posterUrl,
                   coalesce(m.backdropUrl, '') AS backdropUrl, coalesce(m.voteAverage, 0.0) AS voteAverage
            ORDER BY m.voteAverage DESC";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { userId });
            var records = await result.ToListAsync();
            return records.Select(r => new MovieDto(
                r["id"].As<string>(),
                r["title"].As<string>(),
                r["posterUrl"].As<string>(),
                r["backdropUrl"].As<string>(),
                r["voteAverage"].As<double>()
            )).ToList();
        });
    }

    public async Task<List<MovieDto>> GetFavoritedMoviesAsync(string userId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[:FAVORITED]->(m:Movie)
            RETURN m.id AS id, m.title AS title, coalesce(m.posterUrl, '') AS posterUrl,
                   coalesce(m.backdropUrl, '') AS backdropUrl, coalesce(m.voteAverage, 0.0) AS voteAverage
            ORDER BY m.voteAverage DESC";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { userId });
            var records = await result.ToListAsync();
            return records.Select(r => new MovieDto(
                r["id"].As<string>(),
                r["title"].As<string>(),
                r["posterUrl"].As<string>(),
                r["backdropUrl"].As<string>(),
                r["voteAverage"].As<double>()
            )).ToList();
        });
    }

    public async Task AddWatchedAsync(string userId, string movieId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId}), (m:Movie {id: $movieId})
            MERGE (u)-[:WATCHED {watchedAt: datetime()}]->(m)";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx => await tx.RunAsync(cypher, new { userId, movieId }));
    }

    public async Task RemoveWatchedAsync(string userId, string movieId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[w:WATCHED]->(m:Movie {id: $movieId})
            DELETE w";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx => await tx.RunAsync(cypher, new { userId, movieId }));
    }

    public async Task AddFavoriteAsync(string userId, string movieId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId}), (m:Movie {id: $movieId})
            MERGE (u)-[:FAVORITED {favoritedAt: datetime()}]->(m)";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx => await tx.RunAsync(cypher, new { userId, movieId }));
    }

    public async Task RemoveFavoriteAsync(string userId, string movieId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[f:FAVORITED]->(m:Movie {id: $movieId})
            DELETE f";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx => await tx.RunAsync(cypher, new { userId, movieId }));
    }

    public async Task<List<UserDto>> SearchUsersAsync(string search, int limit = 20)
    {
        const string cypher = @"
            MATCH (u:User)
            WHERE toLower(u.displayName) CONTAINS toLower($search)
            RETURN u.id AS id, u.email AS email, u.displayName AS displayName
            ORDER BY u.displayName
            LIMIT $limit";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { search, limit });
            var records = await result.ToListAsync();
            return records.Select(r => new UserDto(
                r["id"].As<string>(),
                r["email"].As<string>(),
                r["displayName"].As<string>()
            )).ToList();
        });
    }

    public async Task<List<UserDto>> GetFriendsAsync(string userId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[:FRIENDS_WITH]->(friend:User)
            RETURN friend.id AS id, friend.email AS email, friend.displayName AS displayName
            ORDER BY friend.displayName";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { userId });
            var records = await result.ToListAsync();
            return records.Select(r => new UserDto(
                r["id"].As<string>(),
                r["email"].As<string>(),
                r["displayName"].As<string>()
            )).ToList();
        });
    }

    public async Task AddFriendAsync(string userId, string friendId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId}), (f:User {id: $friendId})
            MERGE (u)-[:FRIENDS_WITH]->(f)
            MERGE (f)-[:FRIENDS_WITH]->(u)";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx => await tx.RunAsync(cypher, new { userId, friendId }));
    }

    public async Task RemoveFriendAsync(string userId, string friendId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[r1:FRIENDS_WITH]->(f:User {id: $friendId})
            MATCH (f)-[r2:FRIENDS_WITH]->(u)
            DELETE r1, r2";

        await using var session = _driver.AsyncSession();
        await session.ExecuteWriteAsync(async tx => await tx.RunAsync(cypher, new { userId, friendId }));
    }

    public async Task<bool> AreFriendsAsync(string userId, string otherUserId)
    {
        const string cypher = @"
            MATCH (u:User {id: $userId})-[:FRIENDS_WITH]->(friend:User {id: $otherUserId})
            RETURN count(friend) > 0 AS isFriend";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { userId, otherUserId });
            var record = await result.FirstAsync();
            return record["isFriend"].As<bool>();
        });
    }

    public async Task<List<MovieDto>> GetUserFavoritesAsync(string userId, string requesterUserId)
    {
        const string cypher = @"
            MATCH (requested:User {id: $userId})-[:FAVORITED]->(m:Movie)
            WHERE requested.id = $userId
            RETURN m.id AS id, m.title AS title, coalesce(m.posterUrl, '') AS posterUrl,
                   coalesce(m.backdropUrl, '') AS backdropUrl, coalesce(m.voteAverage, 0.0) AS voteAverage
            ORDER BY m.voteAverage DESC";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypher, new { userId, requesterUserId });
            var records = await result.ToListAsync();
            return records.Select(r => new MovieDto(
                r["id"].As<string>(),
                r["title"].As<string>(),
                r["posterUrl"].As<string>(),
                r["backdropUrl"].As<string>(),
                r["voteAverage"].As<double>()
            )).ToList();
        });
    }

    public async Task<List<UserRecommendationDto>> GetRecommendationsAsync(string userId)
    {
        var contentBased = @"
            MATCH (me:User {id: $userId})-[:FAVORITED|WATCHED]->(seed:Movie)
            OPTIONAL MATCH (seed)-[:IN_GENRE]->(g:Genre)<-[:IN_GENRE]-(rec:Movie)
            OPTIONAL MATCH (seed)<-[:ACTED_IN|DIRECTED]-(p:Person)-[:ACTED_IN|DIRECTED]->(rec:Movie)
            WHERE rec.id <> seed.id
              AND NOT (me)-[:WATCHED]->(rec)
              AND NOT (me)-[:FAVORITED]->(rec)
            WITH rec, count(DISTINCT g) AS genreMatches, count(DISTINCT p) AS personMatches
            WHERE genreMatches > 0 OR personMatches > 0
            RETURN rec.id AS movieId, rec.title AS title, rec.posterUrl AS posterUrl,
                   rec.voteAverage AS voteAverage, ((genreMatches * 3) + (personMatches * 2)) AS relevance
            ORDER BY relevance DESC
            LIMIT 10";

        var collaborative = @"
            MATCH (me:User {id: $userId})-[:FAVORITED]->(shared:Movie)<-[:FAVORITED]-(other:User)
            WHERE other.id <> me.id
            MATCH (other)-[:FAVORITED]->(rec:Movie)
            WHERE NOT (me)-[:WATCHED]->(rec) AND NOT (me)-[:FAVORITED]->(rec)
            WITH rec, count(DISTINCT other) AS tasteOverlap
            RETURN rec.id AS movieId, rec.title AS title, rec.posterUrl AS posterUrl,
                   rec.voteAverage AS voteAverage, tasteOverlap
            ORDER BY tasteOverlap DESC
            LIMIT 10";

        var fallbackPopular = @"
            MATCH (me:User {id: $userId})
            MATCH (rec:Movie)
            WHERE NOT (me)-[:WATCHED]->(rec)
              AND NOT (me)-[:FAVORITED]->(rec)
            RETURN rec.id AS movieId, rec.title AS title, rec.posterUrl AS posterUrl,
                   rec.voteAverage AS voteAverage, 1 AS score
            ORDER BY rec.voteAverage DESC
            LIMIT 10";

        await using var session = _driver.AsyncSession();
        return await session.ExecuteReadAsync(async tx =>
        {
            var all = new Dictionary<string, UserRecommendationDto>();

            var content = await tx.RunAsync(contentBased, new { userId });
            foreach (var record in await content.ToListAsync())
            {
                var movieId = record["movieId"].As<string>();
                all[movieId] = new UserRecommendationDto(
                    movieId,
                    record["title"].As<string>(),
                    record["posterUrl"].As<string>(),
                    record["voteAverage"].As<double>(),
                    record["relevance"].As<int>()
                );
            }

            var collaborativeResults = await tx.RunAsync(collaborative, new { userId });
            foreach (var record in await collaborativeResults.ToListAsync())
            {
                var movieId = record["movieId"].As<string>();
                if (all.TryGetValue(movieId, out var existing))
                {
                    all[movieId] = existing with { Score = existing.Score + record["tasteOverlap"].As<int>() };
                }
                else
                {
                    all[movieId] = new UserRecommendationDto(
                        movieId,
                        record["title"].As<string>(),
                        record["posterUrl"].As<string>(),
                        record["voteAverage"].As<double>(),
                        record["tasteOverlap"].As<int>()
                    );
                }
            }

            if (all.Count == 0)
            {
                var popular = await tx.RunAsync(fallbackPopular, new { userId });
                foreach (var record in await popular.ToListAsync())
                {
                    var movieId = record["movieId"].As<string>();
                    all[movieId] = new UserRecommendationDto(
                        movieId,
                        record["title"].As<string>(),
                        record["posterUrl"].As<string>(),
                        record["voteAverage"].As<double>(),
                        record["score"].As<int>()
                    );
                }
            }

            return all.Values.OrderByDescending(x => x.Score).Take(10).ToList();
        });
    }
}
