using AccessSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AccessSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Log> Logs { get; set; }

        // Конструктор без параметров (может быть нужен для миграций)
        public AppDbContext()
        {
        }

        // Конструктор с параметрами для DI
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Строка подключения из appsettings.json будет загружена в Program.cs
            // Здесь оставим заглушку, реальная настройка через UseSqlite в Program
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Уникальность логина
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Начальные роли
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Administrator", Description = "Полный доступ" },
                new Role { Id = 2, Name = "Manager", Description = "Управление пользователями и логами" },
                new Role { Id = 3, Name = "Teacher", Description = "Доступ к браузеру и профилю" },
                new Role { Id = 4, Name = "Student", Description = "Доступ к браузеру и профилю" },
                new Role { Id = 5, Name = "Guest", Description = "Ограниченный временный доступ" }
            );

            // Создание администратора по умолчанию, если его нет (выполнится в миграции или при инициализации)
        }
    }
}