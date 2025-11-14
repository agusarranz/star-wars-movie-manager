using StarWarsMovieManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsMovieManager.Domain.Interfaces
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<Movie> GetByEpisodeIdAsync(int episodeID);
    }
}

