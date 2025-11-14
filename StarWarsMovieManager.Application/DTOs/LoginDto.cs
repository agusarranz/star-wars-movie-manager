using System.ComponentModel.DataAnnotations;

namespace StarWarsMovieManager.Application.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Username es obligatorio")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password es obligatorio")]
        public string Password { get; set; }
    }
}