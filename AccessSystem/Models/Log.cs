using System.ComponentModel.DataAnnotations;

namespace AccessSystem.Models
{
    public class Log
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string? Username { get; set; }

        [MaxLength(45)]
        public string? IpAddress { get; set; }

        [Required, MaxLength(50)]
        public string Action { get; set; } = string.Empty;

        public string? Details { get; set; }

        [Required, MaxLength(20)]
        public string Level { get; set; } = "Info"; // Info, Warning, Error
    }
}