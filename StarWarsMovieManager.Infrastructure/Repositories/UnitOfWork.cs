using StarWarsMovieManager.Domain.Interfaces;
using StarWarsMovieManager.Infrastructure.Data;

namespace StarWarsMovieManager.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            Movies = new MovieRepository(context);
        }

        public IUserRepository Users { get; private set; }
        public IMovieRepository Movies { get; private set; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}