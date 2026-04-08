using AccessSystem.Models;
using AccessSystem.Data;
using AccessSystem.Helpers;
using AccessSystem.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AccessSystem.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;

        public AuthService(AppDbContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<(bool success, string message, User? user)> LoginAsync(string username, string password, string ipAddress)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username && !u.IsDeleted);

            if (user == null)
            {
                await _logService.AddLogAsync("Login", $"Неудачная попытка входа: пользователь '{username}' не найден", "Warning", username, ipAddress);
                return (false, "Неверный логин или пароль", null);
            }

            if (!user.IsActive)
            {
                await _logService.AddLogAsync("Login", $"Попытка входа в неактивную учетную запись: {username}", "Warning", username, ipAddress);
                return (false, "Учетная запись деактивирована", null);
            }

            if (user.IsLocked && user.LockedUntil > DateTime.UtcNow)
            {
                var remaining = (user.LockedUntil.Value - DateTime.UtcNow).Minutes;
                await _logService.AddLogAsync("Login", $"Попытка входа в заблокированную учетную запись: {username}", "Warning", username, ipAddress);
                return (false, $"Учетная запись заблокирована на {remaining} минут", null);
            }
            else if (user.IsLocked && user.LockedUntil <= DateTime.UtcNow)
            {
                user.IsLocked = false;
                user.FailedLoginAttempts = 0;
                await _context.SaveChangesAsync();
            }

            bool passwordValid = PasswordHelper.VerifyPassword(password, user.PasswordHash);
            if (!passwordValid)
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= 5)
                {
                    user.IsLocked = true;
                    user.LockedUntil = DateTime.UtcNow.AddMinutes(15);
                    await _context.SaveChangesAsync();
                    await _logService.AddLogAsync("Login", $"Учетная запись {username} заблокирована на 15 минут (5 неудачных попыток)", "Error", username, ipAddress);
                    return (false, "Учетная запись заблокирована на 15 минут", null);
                }
                await _context.SaveChangesAsync();
                await _logService.AddLogAsync("Login", $"Неверный пароль для {username} (попытка {user.FailedLoginAttempts}/5)", "Warning", username, ipAddress);
                return (false, "Неверный логин или пароль", null);
            }

            // Успешный вход
            user.FailedLoginAttempts = 0;
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("Login", $"Успешный вход", "Info", username, ipAddress);
            return (true, "Вход выполнен", user);
        }

        public async Task<User> CreateGuestAsync(string guestName, string ipAddress)
        {
            var guestRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Guest");
            var guest = new User
            {
                Username = $"guest_{Guid.NewGuid():N}",
                FullName = guestName,
                PasswordHash = PasswordHelper.HashPassword(Guid.NewGuid().ToString()), // случайный пароль
                RoleId = guestRole!.Id,
                IsGuest = true,
                GuestExpiry = DateTime.UtcNow.AddHours(1),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.Users.Add(guest);
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("GuestLogin", $"Гостевой вход: {guestName}", "Info", guest.Username, ipAddress);
            return guest;
        }
    }
}