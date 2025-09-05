using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WeatherNotificationApi.DTOs;
using WeatherNotificationApi.Models;

namespace WeatherNotificationApi.Services
{
    public class UserService
    {
        private readonly WeatherNotifierDbContext _context;

        public UserService(WeatherNotifierDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message)> RegisterAsync(UserRegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                return (false, "Bu email zaten kayıtlı.");

            var user = new User
            {
                Name = request.Name,
                Surname = request.Surname,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, "Kayıt başarılı.");
        }

        public async Task<(bool Success, string Message)> LoginAsync(UserLoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return (false, "Kullanıcı bulunamadı.");

            if (user.PasswordHash != HashPassword(request.Password))
                return (false, "Şifre hatalı.");

            return (true, "Giriş başarılı.");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}