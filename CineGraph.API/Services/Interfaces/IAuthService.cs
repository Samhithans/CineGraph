using CineGraph.Models.Dto;

namespace CineGraph.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(string email, string password, string displayName);
    Task<AuthResultDto> LoginAsync(string email, string password);
}
