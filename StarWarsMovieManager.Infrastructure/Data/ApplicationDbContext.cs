using System;
using Microsoft.EntityFrameworkCore;
using StarWarsMovieManager.Domain.Entities;

namespace StarWarsMovieManager.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u =>u.Email).IsUnique();
            modelBuilder.Entity<Movie>().HasIndex(m => m.EpisodeId).IsUnique();
        }
    }
}
