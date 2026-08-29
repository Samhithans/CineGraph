using System.Security.Claims;

namespace CineGraph.Services.Interfaces;

public interface ICurrentUserService
{
    ClaimsPrincipal User { get; }
    string? UserId { get; }
    string? Email { get; }
}
