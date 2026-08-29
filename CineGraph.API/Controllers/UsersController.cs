using CineGraph.Models.Dto;
using CineGraph.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineGraph.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;

    public UsersController(IUserService userService, ICurrentUserService currentUserService)
    {
        _userService = userService;
        _currentUserService = currentUserService;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        return Ok(await _userService.GetCurrentUserAsync(userId));
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> SearchUsers([FromQuery] string search)
    {
        return Ok(await _userService.SearchUsersAsync(search));
    }

    [HttpGet("me/watched")]
    public async Task<ActionResult<List<MovieDto>>> GetWatched()
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        return Ok(await _userService.GetWatchedMoviesAsync(userId));
    }

    [HttpPost("me/watched/{movieId}")]
    public async Task<IActionResult> AddWatched(string movieId)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        await _userService.ToggleWatchedAsync(userId, movieId);
        return Ok();
    }

    [HttpDelete("me/watched/{movieId}")]
    public async Task<IActionResult> RemoveWatched(string movieId)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        await _userService.RemoveWatchedAsync(userId, movieId);
        return Ok();
    }

    [HttpGet("me/favorites")]
    public async Task<ActionResult<List<MovieDto>>> GetFavorites()
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        return Ok(await _userService.GetFavoritedMoviesAsync(userId));
    }

    [HttpPost("me/favorites/{movieId}")]
    public async Task<IActionResult> AddFavorite(string movieId)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        await _userService.ToggleFavoriteAsync(userId, movieId);
        return Ok();
    }

    [HttpDelete("me/favorites/{movieId}")]
    public async Task<IActionResult> RemoveFavorite(string movieId)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        await _userService.RemoveFavoriteAsync(userId, movieId);
        return Ok();
    }

    [HttpGet("me/recommendations")]
    public async Task<ActionResult<List<UserRecommendationDto>>> GetRecommendations()
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        return Ok(await _userService.GetRecommendationsAsync(userId));
    }

    [HttpGet("me/friends")]
    public async Task<ActionResult<List<UserDto>>> GetFriends()
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        return Ok(await _userService.GetFriendsAsync(userId));
    }

    [HttpPost("me/friends/{userId}")]
    public async Task<IActionResult> AddFriend(string userId)
    {
        var me = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        await _userService.AddFriendAsync(me, userId);
        return Ok();
    }

    [HttpDelete("me/friends/{userId}")]
    public async Task<IActionResult> RemoveFriend(string userId)
    {
        var me = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        await _userService.RemoveFriendAsync(me, userId);
        return Ok();
    }

    [HttpGet("{userId}/favorites")]
    public async Task<ActionResult<List<MovieDto>>> GetUserFavorites(string userId)
    {
        var requesterUserId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
        try
        {
            return Ok(await _userService.GetFriendFavoritesAsync(userId, requesterUserId));
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You must be friends with this user to view their favorites." });
        }
    }
}
