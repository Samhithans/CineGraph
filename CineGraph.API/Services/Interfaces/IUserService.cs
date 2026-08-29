using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces;

public interface IUserService
{
    Task<UserDto> GetCurrentUserAsync(string userId);
    Task<List<MovieDto>> GetWatchedMoviesAsync(string userId);
    Task ToggleWatchedAsync(string userId, string movieId);
    Task RemoveWatchedAsync(string userId, string movieId);
    Task<List<MovieDto>> GetFavoritedMoviesAsync(string userId);
    Task ToggleFavoriteAsync(string userId, string movieId);
    Task RemoveFavoriteAsync(string userId, string movieId);
    Task<List<UserDto>> SearchUsersAsync(string search);
    Task<List<UserDto>> GetFriendsAsync(string userId);
    Task AddFriendAsync(string userId, string friendId);
    Task RemoveFriendAsync(string userId, string friendId);
    Task<List<MovieDto>> GetFriendFavoritesAsync(string userId, string requesterUserId);
    Task<List<UserRecommendationDto>> GetRecommendationsAsync(string userId);
}
