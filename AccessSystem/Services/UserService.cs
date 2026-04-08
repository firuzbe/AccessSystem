using AccessSystem.Models;   // если ваше корневое пространство имён другое – замените
using AccessSystem.Data;
using AccessSystem.Helpers;
using AccessSystem.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AccessSystem.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;

        public UserService(AppDbContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<List<User>> GetAllUsersAsync(bool includeDeleted = false)
        {
            var query = _context.Users.Include(u => u.Role).AsQueryable();
            if (!includeDeleted)
                query = query.Where(u => !u.IsDeleted);
            return await query.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> CreateUserAsync(string fullName, string username, string password, int roleId, string? email, string creatorUsername, string ipAddress)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return false;

            var user = new User
            {
                FullName = fullName,
                Username = username,
                PasswordHash = PasswordHelper.HashPassword(password),
                RoleId = roleId,
                Email = email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("CreateUser", $"Создан пользователь {username} с ролью {roleId}", "Info", creatorUsername, ipAddress);
            return true;
        }

        public async Task<bool> UpdateUserAsync(int userId, string fullName, int roleId, bool isActive, string updaterUsername, string ipAddress)
        {
            var user = await GetUserByIdAsync(userId);
            if (user == null) return false;

            user.FullName = fullName;
            user.RoleId = roleId;
            user.IsActive = isActive;
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("UpdateUser", $"Обновлен пользователь {user.Username}: ФИО={fullName}, роль={roleId}, активен={isActive}", "Info", updaterUsername, ipAddress);
            return true;
        }

        public async Task<bool> ResetPasswordAsync(int userId, string newPassword, string resetterUsername, string ipAddress)
        {
            var user = await GetUserByIdAsync(userId);
            if (user == null) return false;

            user.PasswordHash = PasswordHelper.HashPassword(newPassword);
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("ResetPassword", $"Сброс пароля для {user.Username}", "Info", resetterUsername, ipAddress);
            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId, string deleterUsername, string ipAddress)
        {
            var user = await GetUserByIdAsync(userId);
            if (user == null || user.IsGuest) return false;

            user.IsDeleted = true;
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("DeleteUser", $"Пользователь {user.Username} помечен как удаленный", "Info", deleterUsername, ipAddress);
            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword, string ipAddress)
        {
            var user = await GetUserByIdAsync(userId);
            if (user == null) return false;

            if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash))
                return false;

            if (!ValidationHelper.IsPasswordComplex(newPassword))
                return false;

            user.PasswordHash = PasswordHelper.HashPassword(newPassword);
            await _context.SaveChangesAsync();
            await _logService.AddLogAsync("ChangePassword", $"Смена пароля для {user.Username}", "Info", user.Username, ipAddress);
            return true;
        }
    }
}