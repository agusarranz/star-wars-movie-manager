using System;
using StarWarsMovieManager.Domain.Enums;

namespace StarWarsMovieManager.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public User(string username, string email, string passwordHash)
        {
            Id = Guid.NewGuid();
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            Role = UserRole.Regular;
            CreatedAt = DateTime.UtcNow;
        }

        private User() { }
    }
}
