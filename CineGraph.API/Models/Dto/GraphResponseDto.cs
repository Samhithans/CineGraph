namespace CineGraph.Models.Dto
{
    public record GraphResponseDto(
        List<GraphNode> Nodes,
        List<GraphLink> Links
    );

    public record GraphNode(
        string Id,
        string Name,
        string Label,
        string ImageUrl
    );

    public record GraphLink(
        string Source, // Maps to Node.Id
        string Target, // Maps to Node.Id
        int Weight     // Represents collaboration count or edge strength
    );
}
