using System.ComponentModel.DataAnnotations;
using System.Data;

namespace AccessSystem.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsLocked { get; set; } = false;
        public DateTime? LockedUntil { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsGuest { get; set; } = false;
        public DateTime? GuestExpiry { get; set; }
        public bool IsDeleted { get; set; } = false; // Soft delete

        // Поля для будущей интеграции с Moodle
        public string? MoodleUsername { get; set; }
        public string? MoodlePasswordHash { get; set; }
    }
}