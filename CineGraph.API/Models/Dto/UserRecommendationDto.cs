namespace CineGraph.Models.Dto;

public record UserRecommendationDto(
    string MovieId,
    string Title,
    string PosterUrl,
    double VoteAverage,
    int Score
);
