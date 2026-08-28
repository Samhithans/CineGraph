namespace CineGraph.Models.Dto
{
    public record MovieDetailDto(
        string Id,
        string Title,
        string PosterUrl,
        string BackdropUrl,
        double VoteAverage,
        List<PersonDto> Cast,
        List<PersonDto> Directors,
        List<string> Genres
    );
}
