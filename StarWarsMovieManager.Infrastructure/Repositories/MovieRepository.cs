using Microsoft.EntityFrameworkCore;
using StarWarsMovieManager.Domain.Entities;
using StarWarsMovieManager.Domain.Interfaces;
using StarWarsMovieManager.Infrastructure.Data;
using System.Linq.Expressions;

namespace StarWarsMovieManager.Infrastructure.Repositories
{
    public class MovieRepository : IGenericRepository<Movie>, IMovieRepository
    {
        private readonly ApplicationDbContext _context;

        public MovieRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Movie>> GetAllAsync() => await _context.Movies.ToListAsync();
        public async Task<Movie> GetByIdAsync(Guid id) => await _context.Movies.FindAsync(id);
        public async Task AddAsync(Movie movie) => await _context.Movies.AddAsync(movie);
        public void Update(Movie movie) => _context.Movies.Update(movie);

        public async void Delete(Guid id)
        {
            var movie = await GetByIdAsync(id);
            if (movie != null) _context.Movies.Remove(movie);
        }

        public async Task<IEnumerable<Movie>> FindAsync(Expression<Func<Movie, bool>> predicate) =>
            await _context.Movies.Where(predicate).ToListAsync();

        // ✅ CORREGIDO: "Async" con "c"
        public async Task<Movie> GetByEpisodeIdAsync(int episodeId) =>
            await _context.Movies.FirstOrDefaultAsync(m => m.EpisodeId == episodeId);
    }
}