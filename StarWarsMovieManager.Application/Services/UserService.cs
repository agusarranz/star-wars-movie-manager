using System.Threading.Tasks;
using BCrypt.Net;  // ✅ CORRECTO
using StarWarsMovieManager.Application.DTOs;
using StarWarsMovieManager.Application.Services;
using StarWarsMovieManager.Domain.Entities;
using StarWarsMovieManager.Domain.Interfaces;
using StarWarsMovieManager.Domain.Enums;

namespace StarWarsMovieManager.Application.Services
{
        public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;

        public UserService(IUnitOfWork unitOfWork, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
        }

        public async Task<(bool Success, string ErrorMessage, string Token)> RegisterAsync(RegisterDto dto)
        {
            if (await _unitOfWork.Users.GetByUsernameAsync(dto.Username) != null)
                return (false, "Usuario ya existe", string.Empty); // ✅ string.Empty en lugar de null

            if (await _unitOfWork.Users.GetByEmailAsync(dto.Email) != null)
                return (false, "Email ya registrado", string.Empty); // ✅ string.Empty

            // ✅ Método CORRECTO de BCrypt
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User(dto.Username, dto.Email, passwordHash);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            var token = _jwtService.GenerateToken(user);
            return (true, string.Empty, token);
        }

        public async Task<(bool Success, string Token)> LoginAsync(LoginDto dto)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(dto.Username);

            if (user == null)
                return (false, string.Empty); // ✅ string.Empty

            // ✅ Método CORRECTO de BCrypt
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return (false, string.Empty); // ✅ string.Empty

            var token = _jwtService.GenerateToken(user);
            return (true, token);
        }
    }
}