using System;

namespace StarWarsMovieManager.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IMovieRepository Movies { get; }
        Task<int> CompleteAsync();
    }
}