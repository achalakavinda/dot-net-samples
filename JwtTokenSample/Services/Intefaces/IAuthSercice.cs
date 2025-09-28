using JwtTokenSample.Enitities;
using JwtTokenSample.Enitities.Models;

namespace JwtTokenSample.Services.Intefaces
{
    public interface IAuthSercice
    {
        Task<string?> LoginAsync(UserDto request);
        Task<User?> RegisterAsync(UserDto request);
    }
}
