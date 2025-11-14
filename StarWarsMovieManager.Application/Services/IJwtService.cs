using StarWarsMovieManager.Domain.Entities;

namespace StarWarsMovieManager.Application.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}