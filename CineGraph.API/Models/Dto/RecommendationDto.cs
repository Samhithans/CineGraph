namespace CineGraph.Models.Dto
{
    public record RecommendationDto(
        string MovieId,
        string Title,
        string PosterUrl,
        double VoteAverage,
        List<string> SharedPeople,
        int SharedCount
    );
}
