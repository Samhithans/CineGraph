using Neo4j.Driver;

namespace CineGraph.Models.Domain;

public record User(
    string Id,
    string Email,
    string PasswordHash,
    string DisplayName,
    ZonedDateTime CreatedAt
);
