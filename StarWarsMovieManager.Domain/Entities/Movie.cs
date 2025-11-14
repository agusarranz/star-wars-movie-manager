using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsMovieManager.Domain.Entities
{
    public class Movie
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Director { get; set; }
        public int EpisodeId { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool IsFromSwapi { get; set; }

        public Movie(string title, string director, int episodeId, DateTime releaseDate)
        {
            Id = Guid.NewGuid();
            Title = title;
            Director = director;
            EpisodeId = episodeId;
            ReleaseDate = releaseDate;
            IsFromSwapi = true;
        }

        private Movie() { }
    }
}
