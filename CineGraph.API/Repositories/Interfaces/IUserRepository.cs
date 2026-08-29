using CineGraph.Models.Domain;
using CineGraph.Models.Dto;

namespace CineGraph.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(string userId);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<User> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task<List<MovieDto>> GetWatchedMoviesAsync(string userId);
    Task<List<MovieDto>> GetFavoritedMoviesAsync(string userId);
    Task AddWatchedAsync(string userId, string movieId);
    Task RemoveWatchedAsync(string userId, string movieId);
    Task AddFavoriteAsync(string userId, string movieId);
    Task RemoveFavoriteAsync(string userId, string movieId);
    Task<List<UserDto>> SearchUsersAsync(string search, int limit = 20);
    Task<List<UserDto>> GetFriendsAsync(string userId);
    Task AddFriendAsync(string userId, string friendId);
    Task RemoveFriendAsync(string userId, string friendId);
    Task<bool> AreFriendsAsync(string userId, string otherUserId);
    Task<List<MovieDto>> GetUserFavoritesAsync(string userId, string requesterUserId);
    Task<List<UserRecommendationDto>> GetRecommendationsAsync(string userId);
}
