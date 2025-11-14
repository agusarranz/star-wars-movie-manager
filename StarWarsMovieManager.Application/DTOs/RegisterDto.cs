using System.ComponentModel.DataAnnotations;

namespace StarWarsMovieManager.Application.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Username es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username debe tener entre 3 y 50 caracteres")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password es obligatorio")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password debe tener al menos 6 caracteres")]
        public string Password { get; set; }
    }
}