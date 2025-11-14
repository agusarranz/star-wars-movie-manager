using System.Threading.Tasks;
using StarWarsMovieManager.Application.DTOs;

namespace StarWarsMovieManager.Application.Services
{
    public interface IUserService
    {
        Task<(bool Success, string ErrorMessage, string Token)> RegisterAsync(RegisterDto dto);
        Task<(bool Success, string Token)> LoginAsync(LoginDto dto);
    }
}