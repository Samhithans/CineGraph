using System.Text.Json.Serialization;

namespace CineGraph.Models.Tmdb
{
    public record TmdbDiscoverResponse(
        [property: JsonPropertyName("page")] int Page,
        [property: JsonPropertyName("results")] List<TmdbDiscoverMovieItem> Results,
        [property: JsonPropertyName("total_pages")] int TotalPages
    );

    public record TmdbDiscoverMovieItem(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("title")] string Title
    );

    public record TmdbMovieDetail(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("poster_path")] string? PosterPath,
        [property: JsonPropertyName("backdrop_path")] string? BackdropPath,
        [property: JsonPropertyName("vote_average")] double VoteAverage,
        [property: JsonPropertyName("genres")] List<TmdbGenre> Genres,
        [property: JsonPropertyName("credits")] TmdbCredits? Credits
    );

    public record TmdbGenre(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("name")] string Name
    );

    public record TmdbCredits(
        [property: JsonPropertyName("cast")] List<TmdbCastMember> Cast,
        [property: JsonPropertyName("crew")] List<TmdbCrewMember> Crew
    );

    public record TmdbCastMember(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("order")] int Order,
        [property: JsonPropertyName("profile_path")] string? ProfilePath
    );

    public record TmdbCrewMember(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("job")] string Job,
        [property: JsonPropertyName("profile_path")] string? ProfilePath
    );

    // Flat structure passed to Cypher UNWIND
    public record MovieBatchItem(
        string Id,
        string Title,
        string PosterUrl,
        string BackdropUrl,
        double VoteAverage,
        List<string> Genres,
        List<PersonItem> Cast,
        List<PersonItem> Directors
    );

    public record PersonItem(string Id, string Name, string ProfileUrl);
}