using CineGraph.Models.Dto;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services.Interfaces;

namespace CineGraph.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> GetCurrentUserAsync(string userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        return new UserDto(user.Id, user.Email, user.DisplayName);
    }

    public async Task<List<MovieDto>> GetWatchedMoviesAsync(string userId)
        => await _userRepository.GetWatchedMoviesAsync(userId);

    public async Task ToggleWatchedAsync(string userId, string movieId)
    {
        // no-op if missing; repository implements idempotent MERGE for add and delete path
        await _userRepository.AddWatchedAsync(userId, movieId);
    }

    public async Task RemoveWatchedAsync(string userId, string movieId)
        => await _userRepository.RemoveWatchedAsync(userId, movieId);

    public async Task<List<MovieDto>> GetFavoritedMoviesAsync(string userId)
        => await _userRepository.GetFavoritedMoviesAsync(userId);

    public async Task ToggleFavoriteAsync(string userId, string movieId)
        => await _userRepository.AddFavoriteAsync(userId, movieId);

    public async Task RemoveFavoriteAsync(string userId, string movieId)
        => await _userRepository.RemoveFavoriteAsync(userId, movieId);

    public async Task<List<UserDto>> SearchUsersAsync(string search)
    {
        if (string.IsNullOrWhiteSpace(search) || search.Trim().Length < 2)
            return new List<UserDto>();

        return await _userRepository.SearchUsersAsync(search.Trim());
    }

    public async Task<List<UserDto>> GetFriendsAsync(string userId)
        => await _userRepository.GetFriendsAsync(userId);

    public async Task AddFriendAsync(string userId, string friendId)
        => await _userRepository.AddFriendAsync(userId, friendId);

    public async Task RemoveFriendAsync(string userId, string friendId)
        => await _userRepository.RemoveFriendAsync(userId, friendId);

    public async Task<List<MovieDto>> GetFriendFavoritesAsync(string userId, string requesterUserId)
    {
        var areFriends = await _userRepository.AreFriendsAsync(requesterUserId, userId);
        if (!areFriends)
            throw new UnauthorizedAccessException("You are not friends with this user.");

        return await _userRepository.GetUserFavoritesAsync(userId, requesterUserId);
    }

    public async Task<List<UserRecommendationDto>> GetRecommendationsAsync(string userId)
        => await _userRepository.GetRecommendationsAsync(userId);
}
