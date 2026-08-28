namespace CineGraph.Models.Dto
{
    public record MovieDto(
        string Id,
        string Title,
        string PosterUrl,
        string BackdropUrl,
        double VoteAverage
    );
}
