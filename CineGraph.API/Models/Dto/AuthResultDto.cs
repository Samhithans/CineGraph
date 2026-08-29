namespace CineGraph.Models.Dto;

public record AuthResultDto(
    string Token,
    UserDto User
);
