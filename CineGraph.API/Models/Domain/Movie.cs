namespace CineGraph.Models.Domain
{
    public record Movie(
        string Id,
        string Title,
        string PosterUrl,
        string BackdropUrl,
        double VoteAverage
    );
}
