namespace CineGraph.Models.Raw;

/// <summary>
/// Raw shape of the ego-network Cypher result, before the Service layer
/// reshapes it into a GraphResponseDto (nodes/links) for the frontend.
/// </summary>
public record PersonNetworkRaw(string CenterId, string CenterName, string CenterProfileUrl, List<CollaboratorRaw> Collaborators);

/// <summary>
/// One collaborator entry from the `collect(DISTINCT {...})` map in the Cypher query.
/// Weight is the number of distinct movies shared with the center person.
/// </summary>
public record CollaboratorRaw(string Id, string Name, string ProfileUrl, int Weight);