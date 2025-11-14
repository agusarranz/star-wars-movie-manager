using System.Linq.Expressions;

namespace StarWarsMovieManager.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        void Update(T entity);      // ✅ Sincrónico
        void Delete(Guid id);       // ✅ Sincrónico
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}