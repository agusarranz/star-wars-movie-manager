using StarWarsMovieManager.Domain.Entities;

namespace StarWarsMovieManager.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByUsernameAsync(string userName);
        Task<User> GetByEmailAsync(string email);
    }
}
