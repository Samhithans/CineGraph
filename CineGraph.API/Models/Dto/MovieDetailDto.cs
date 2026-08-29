namespace CineGraph.Models.Dto
{
    public record MoviePersonDto(
        string Id,
        string Name,
        string ProfileUrl
    );

    public record MovieDetailDto(
        string Id,
        string Title,
        string PosterUrl,
        string BackdropUrl,
        double VoteAverage,
        List<MoviePersonDto> Cast,
        List<MoviePersonDto> Directors,
        List<string> Genres
    );
}
